using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Enclave.Modules.DiceRoller.Models;

namespace Enclave.Modules.DiceRoller.Services;

public sealed class HistoryStore
{
    private const int SupportedSchemaVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        IndentCharacter = ' ',
        IndentSize = 2,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectNullableAnnotations = true,
        Converters =
        {
            new JsonStringEnumConverter<RollMode>(
                JsonNamingPolicy.CamelCase,
                allowIntegerValues: false),
        },
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _ioLock = new(1, 1);

    public HistoryStore(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _filePath = Path.GetFullPath(filePath);
    }

    public async Task<RollHistoryFile> LoadAsync(
        CancellationToken cancellationToken = default)
    {
        await _ioLock.WaitAsync(cancellationToken);

        try
        {
            byte[] json;

            try
            {
                json = await File.ReadAllBytesAsync(
                    _filePath,
                    cancellationToken);
            }
            catch (FileNotFoundException)
            {
                return new RollHistoryFile { Entries = [] };
            }
            catch (DirectoryNotFoundException)
            {
                return new RollHistoryFile { Entries = [] };
            }
            var history = JsonSerializer.Deserialize<RollHistoryFile>(
                json,
                JsonOptions)
                ?? throw new JsonException(
                    "The history file cannot contain null.");

            Validate(history);

            return history;
        }
        finally
        {
            _ioLock.Release();
        }
    }

    public async Task SaveAsync(
        RollHistoryFile history,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(history);
        Validate(history);

        await _ioLock.WaitAsync(cancellationToken);

        try
        {
            var json = JsonSerializer.SerializeToUtf8Bytes(
                history,
                JsonOptions);

            Directory.CreateDirectory(
                Path.GetDirectoryName(_filePath)!);

            var temporaryPath = _filePath + ".tmp";

            await File.WriteAllBytesAsync(
                temporaryPath,
                json,
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            File.Move(
                temporaryPath,
                _filePath,
                overwrite: true);
        }
        finally
        {
            _ioLock.Release();
        }
    }

    private static void Validate(RollHistoryFile history)
    {
        if (history.SchemaVersion != SupportedSchemaVersion)
        {
            throw new NotSupportedException(
                $"History schema version {history.SchemaVersion} " +
                "is not supported.");
        }

        if (history.Entries is null)
        {
            throw new JsonException(
                "The history file must contain an entries array.");
        }
    }
}