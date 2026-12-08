Design a layer that stops a popular cached item from overwhelming the database when it expires or is evicted. When one key is requested by thousands of users at once and its entry disappears, many requests can miss the cache together and all hit the same backend query.

The service handles very high read rates on a small set of hot keys, and a slow or failed backend must not turn a brief miss into an outage. Walk me through how you detect a hot key, how concurrent misses are handled, how entries are kept fresh, and how callers are kept from piling up under load.
