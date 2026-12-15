// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Collections.Generic;

namespace Microsoft.Azure.SignalR;

internal static class ServiceEndpointUtility
{
    public static IEnumerable<ServiceEndpoint> Resolve(string connectionString, IEnumerable<ServiceEndpoint> endpoints)
    {
        if (endpoints != null)
        {
            var hasEndpoints = false;
            foreach (var endpoint in endpoints)
            {
                hasEndpoints = true;
                yield return endpoint;
            }

            if (hasEndpoints)
            {
                yield break;
            }
        }

        if (!string.IsNullOrEmpty(connectionString))
        {
            yield return new ServiceEndpoint(connectionString);
        }
    }
}