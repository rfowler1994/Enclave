using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Enclave.ViewModels;

namespace Enclave.Views;

public partial class WorkspacePanelView : UserControl
{
    [Flags]
    private enum ResizeEdge
    {
        None = 0,
        Left = 1,
        Right = 2,
        Top = 4,
        Bottom = 8,
        TopLeft = Top | Left,
        TopRight = Top | Right,
        BottomLeft = Bottom | Left,
        BottomRight = Bottom | Right
    }

    private IPointer? _activePointer;
    private Control? _captureSurface;
    private Canvas? _workspace;
    private WorkspacePanelViewModel? _panel;

    private Point _pointerStart;
    private Rect _boundsStart;
    private ResizeEdge _edges;

    public WorkspacePanelView()
    {
        InitializeComponent();

        WireSurface(TitleBar);

        foreach (var handle in ResizeHandles.Children)
            WireSurface(handle);

        DataContextChanged += (_, _) => EndInteraction();
    }

    private void WireSurface(Control surface)
    {
        surface.PointerPressed += Surface_PointerPressed;
        surface.PointerMoved += Surface_PointerMoved;
        surface.PointerReleased += Surface_PointerReleased;
        surface.PointerCaptureLost += Surface_PointerCaptureLost;
    }

    private void Surface_PointerPressed(
        object? sender,
        PointerPressedEventArgs e)
    {
        if (_activePointer is not null || sender is not Control surface)
            return;

        if (!e.GetCurrentPoint(surface).Properties.IsLeftButtonPressed)
            return;

        if (DataContext is not WorkspacePanelViewModel panel)
            return;

        var workspace = this.FindAncestorOfType<Canvas>();

        if (workspace is null)
            return;

        var edges = ResizeEdge.None;

        if (surface.Tag is string tag &&
            !Enum.TryParse(tag, out edges))
        {
            return;
        }

        _panel = panel;
        _workspace = workspace;
        _edges = edges;
        _pointerStart = e.GetPosition(workspace);
        _boundsStart = new Rect(
            panel.X, panel.Y, panel.Width, panel.Height);

        _captureSurface = surface;
        _activePointer = e.Pointer;

        e.Pointer.Capture(surface);
        e.Handled = true;
    }

    private void Surface_PointerMoved(
        object? sender,
        PointerEventArgs e)
    {
        if (e.Pointer != _activePointer ||
            _panel is null ||
            _workspace is null ||
            _captureSurface is null)
        {
            return;
        }

        if (DataContext != _panel ||
            !e.GetCurrentPoint(_captureSurface).Properties.IsLeftButtonPressed)
        {
            EndInteraction();
            return;
        }

        var delta = e.GetPosition(_workspace) - _pointerStart;

        var x = _boundsStart.X;
        var y = _boundsStart.Y;
        var width = _boundsStart.Width;
        var height = _boundsStart.Height;

        if (_edges == ResizeEdge.None)
        {
            // The title bar has no resize tag, so it moves the panel.
            x += delta.X;
            y += delta.Y;
        }
        else
        {
            if (_edges.HasFlag(ResizeEdge.Left))
            {
                width = Math.Max(
                    _panel.MinimumWidth,
                    _boundsStart.Width - delta.X);

                // Preserve the original right edge.
                x = _boundsStart.Right - width;
            }

            if (_edges.HasFlag(ResizeEdge.Right))
            {
                width = Math.Max(
                    _panel.MinimumWidth,
                    _boundsStart.Width + delta.X);
            }

            if (_edges.HasFlag(ResizeEdge.Top))
            {
                height = Math.Max(
                    _panel.MinimumHeight,
                    _boundsStart.Height - delta.Y);

                // Preserve the original bottom edge.
                y = _boundsStart.Bottom - height;
            }

            if (_edges.HasFlag(ResizeEdge.Bottom))
            {
                height = Math.Max(
                    _panel.MinimumHeight,
                    _boundsStart.Height + delta.Y);
            }
        }

        _panel.Width = width;
        _panel.Height = height;
        _panel.X = x;
        _panel.Y = y;

        e.Handled = true;
    }

    private void Surface_PointerReleased(
        object? sender,
        PointerReleasedEventArgs e)
    {
        if (e.Pointer == _activePointer &&
            e.InitialPressMouseButton == MouseButton.Left)
        {
            EndInteraction();
            e.Handled = true;
        }
    }

    private void Surface_PointerCaptureLost(
        object? sender,
        PointerCaptureLostEventArgs e)
    {
        if (e.Pointer == _activePointer)
            EndInteraction();
    }

    protected override void OnDetachedFromVisualTree(
        VisualTreeAttachmentEventArgs e)
    {
        EndInteraction();
        base.OnDetachedFromVisualTree(e);
    }

    private void EndInteraction()
    {
        var pointer = _activePointer;
        var surface = _captureSurface;

        // Clear state before releasing capture.
        _activePointer = null;
        _captureSurface = null;
        _workspace = null;
        _panel = null;

        if (pointer is not null &&
            surface is not null &&
            pointer.Captured == surface)
        {
            pointer.Capture(null);
        }
    }
}