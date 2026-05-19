// Copyright (c) Microsoft. All rights reserved.

using System.Collections.Generic;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Microsoft.Azure.Cosmos.VectorData.Tests;

[TestClass]
public sealed class CosmosNoSqlOptionsTests
{
    [TestMethod]
    public void CollectionOptionsPropertiesCanBeConfigured()
    {
        JsonSerializerOptions serializerOptions = new(JsonSerializerDefaults.Web);
        CosmosNoSqlCollectionOptions source = new()
        {
            JsonSerializerOptions = serializerOptions,
            PartitionKeyProperties = new[] { "tenantId", "category" },
            Automatic = false,
            IndexingMode = IndexingMode.None,
        };

        Assert.AreSame(serializerOptions, source.JsonSerializerOptions);
        CollectionAssert.AreEqual(
            new List<string> { "tenantId", "category" },
            new List<string>(source.PartitionKeyProperties!));
        Assert.IsFalse(source.Automatic);
        Assert.AreEqual(IndexingMode.None, source.IndexingMode);
    }

    [TestMethod]
    public void VectorStoreOptionsPropertiesCanBeConfigured()
    {
        JsonSerializerOptions serializerOptions = new(JsonSerializerDefaults.Web);
        CosmosNoSqlVectorStoreOptions source = new()
        {
            JsonSerializerOptions = serializerOptions,
        };

        Assert.AreSame(serializerOptions, source.JsonSerializerOptions);
    }
}
