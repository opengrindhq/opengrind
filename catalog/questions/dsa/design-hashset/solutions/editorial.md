## Scan a list

Keep every key in one list. `add` searches the list and appends the key only if it is missing. `remove` finds the key and deletes it. `contains` searches for the key. Each call searches through the whole list, so the work for one call grows with the number of keys stored. It is correct, and it is the baseline the next method has to beat.

## Buckets

Pick a fixed number of buckets, here 1,000. Each bucket is a list. A key goes into the bucket at position `key mod 1000`. Two keys can land in the same bucket, but when the keys are spread out, each bucket stays short.

Every call finds one bucket straight away and looks only inside it:

- `add` checks its bucket for the key and appends the key only if it is missing.
- `remove` finds the key in its bucket and deletes it, if it is there.
- `contains` checks its bucket.

On the first example: add 2 goes into bucket 2, and add 3 goes into bucket 3. `contains 2` looks only in bucket 2 and finds it. `contains 5` looks in bucket 5, which is empty, so the answer is false. The second `add 3` finds 3 already in bucket 3 and does nothing. `remove 3` deletes it, so `contains 3` is false.

Time per call is O(1) on average, and space is O(n + 1000) for n keys. The bucket count is a fixed choice. If many keys share one bucket, that call becomes a search through those keys.

The keys here go up to 10^6, so one flag per possible key would also work. Buckets are the idea that still works when the key range is far larger than the number of keys stored.
