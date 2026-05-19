// Copyright (c) Microsoft. All rights reserved.

using VectorData.ConformanceTests.Support;

namespace Microsoft.Azure.Cosmos.VectorData.ConformanceTests.Support;

public sealed class CosmosNoSqlFixture : VectorStoreFixture
{
    public override TestStore TestStore => CosmosNoSqlTestStore.Instance;
}
