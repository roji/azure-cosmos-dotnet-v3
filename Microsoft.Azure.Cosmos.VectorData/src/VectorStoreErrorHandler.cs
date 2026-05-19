// Copyright (c) Microsoft. All rights reserved.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Extensions.VectorData;

#pragma warning disable MEVD9000 // Experimental vector data abstractions.

[ExcludeFromCodeCoverage]
internal static class VectorStoreErrorHandler
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static async Task<TResult> RunOperationAsync<TResult, TException>(
        VectorStoreCollectionMetadata metadata,
        string operationName,
        Func<Task<TResult>> operation)
        where TException : Exception
    {
        try
        {
            return await operation.Invoke().ConfigureAwait(false);
        }
        catch (AggregateException ex) when (ex.InnerException is TException)
        {
            throw CreateException(metadata, operationName, ex);
        }
        catch (TException ex)
        {
            throw CreateException(metadata, operationName, ex);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult RunOperation<TResult, TException>(
        VectorStoreMetadata metadata,
        string operationName,
        Func<TResult> operation)
        where TException : Exception
        => RunOperation<TResult, TException>(
            new VectorStoreCollectionMetadata
            {
                CollectionName = null,
                VectorStoreName = metadata.VectorStoreName,
                VectorStoreSystemName = metadata.VectorStoreSystemName,
            },
            operationName,
            operation);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TResult RunOperation<TResult, TException>(
        VectorStoreCollectionMetadata metadata,
        string operationName,
        Func<TResult> operation)
        where TException : Exception
    {
        try
        {
            return operation.Invoke();
        }
        catch (AggregateException ex) when (ex.InnerException is TException)
        {
            throw CreateException(metadata, operationName, ex);
        }
        catch (TException ex)
        {
            throw CreateException(metadata, operationName, ex);
        }
    }

    public readonly struct ConfiguredCancelableErrorHandlingAsyncEnumerable<TResult, TException>
        where TException : Exception
    {
        private readonly ConfiguredCancelableAsyncEnumerable<TResult> enumerable;
        private readonly VectorStoreCollectionMetadata metadata;
        private readonly string operationName;

        public ConfiguredCancelableErrorHandlingAsyncEnumerable(
            ConfiguredCancelableAsyncEnumerable<TResult> enumerable,
            VectorStoreCollectionMetadata metadata,
            string operationName)
        {
            this.enumerable = enumerable;
            this.metadata = metadata;
            this.operationName = operationName;
        }

        public Enumerator GetAsyncEnumerator(CancellationToken cancellationToken = default)
            => new(this.enumerable.WithCancellation(cancellationToken).GetAsyncEnumerator(), this.metadata, this.operationName);

        public ConfiguredCancelableErrorHandlingAsyncEnumerable<TResult, TException> ConfigureAwait(bool continueOnCapturedContext)
            => new(this.enumerable.ConfigureAwait(continueOnCapturedContext), this.metadata, this.operationName);

        public readonly struct Enumerator
        {
            private readonly ConfiguredCancelableAsyncEnumerable<TResult>.Enumerator enumerator;
            private readonly VectorStoreCollectionMetadata metadata;
            private readonly string operationName;

            public Enumerator(
                ConfiguredCancelableAsyncEnumerable<TResult>.Enumerator enumerator,
                VectorStoreCollectionMetadata metadata,
                string operationName)
            {
                this.enumerator = enumerator;
                this.metadata = metadata;
                this.operationName = operationName;
            }

            public async ValueTask<bool> MoveNextAsync()
            {
                try
                {
                    return await this.enumerator.MoveNextAsync();
                }
                catch (AggregateException ex) when (ex.InnerException is TException)
                {
                    throw CreateException(this.metadata, this.operationName, ex);
                }
                catch (TException ex)
                {
                    throw CreateException(this.metadata, this.operationName, ex);
                }
            }

            public TResult Current => this.enumerator.Current;
        }
    }

    private static VectorStoreException CreateException(VectorStoreCollectionMetadata metadata, string operationName, Exception exception)
        => new("Call to vector store failed.", exception)
        {
            VectorStoreSystemName = metadata.VectorStoreSystemName,
            VectorStoreName = metadata.VectorStoreName,
            CollectionName = metadata.CollectionName,
            OperationName = operationName,
        };
}
