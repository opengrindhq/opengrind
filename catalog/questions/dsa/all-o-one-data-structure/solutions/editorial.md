## Count in a map, scan on every query

Keep a count for each key in a map. `inc` and `dec` change one entry. A query goes through every key in the map and returns the one with the highest or lowest count, or an empty string if the map is empty.

This is correct, and each update is O(1) on average. But each query takes O(n), where n is the number of keys stored. With many keys and many queries, the total work becomes too large.

## Buckets in a sorted linked list

Keep one bucket for each count that is in use. A bucket holds the set of keys with that count. The buckets form a doubly linked list in ascending count order, with a sentinel at each end. A map takes each key to its bucket.

When a key goes up by one, its new bucket is the one right after its old bucket. If that next bucket is not there with the right count, create it. Move the key over, and remove the old bucket if it is now empty. A `dec` works the same way in reverse. A key whose count drops to 0 is removed from the map.

A query reads the first bucket for the lowest key, or the last bucket for the highest. Any key in that bucket is a correct answer.

On the first example, after `inc cat`, `inc cat`, `inc dog`, the buckets are: count 1 with dog, then count 2 with cat. The lowest key is dog and the highest is cat. Two more `inc dog` make the buckets count 2 with cat and count 3 with dog, so the answers swap.

Each call does a fixed number of pointer changes and set operations, so each is O(1) on average.
