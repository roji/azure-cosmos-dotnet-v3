// Copyright (c) Microsoft. All rights reserved.

using Microsoft.Azure.Cosmos.VectorData.ConformanceTests.Support;
using VectorData.ConformanceTests;
using Xunit;

namespace Microsoft.Azure.Cosmos.VectorData.ConformanceTests;

public sealed class CosmosNoSqlCollectionManagementTests(CosmosNoSqlFixture fixture)
    : CollectionManagementTests<string>(fixture), IClassFixture<CosmosNoSqlFixture>
{
}
