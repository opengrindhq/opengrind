## Keep a list of pairs and scan it

Store each pair as a `[key, value]` entry in a list. To put a key, look through the list. If the key is there, replace its value; otherwise add a new entry. To get a key, look through the list and return its value, or `-1` if it is not there. To remove a key, find its entry and delete it.

Every call may scan every stored pair, so it costs O(n) time for n stored pairs, with O(n) space. It is correct. At these limits it still finishes, but the work per call grows with every pair stored, so it is the version to improve.

## Hash the key into buckets

Spread the keys over a fixed number of buckets, here 1,000, by taking the key's remainder when divided by 1,000. Each bucket is a short list of pairs, and a call scans only the bucket for its key. When the keys are spread out, each bucket holds only a few pairs, so a call is fast on average. If many keys share a remainder, that bucket grows, and a call can take O(n / 1000) time.

## Use one slot for every key

The keys are at most 10^6, so give every possible key its own slot in an array of 1,000,001 values. Store a value at its key's index, and `-1` in every slot with no value. Then put, get and remove each change or read one slot, which is O(1) time per call.

Each map uses about a million slots whatever it holds. That is fine at this limit. With keys up to a billion, that cost would be too high, and a hash function with buckets would be the right choice.

## Walkthrough

Take example 1. `put(5, 50)` writes 50 into slot 5, and `put(7, 70)` writes 70 into slot 7. `get(5)` reads 50. `get(6)` reads -1, since slot 6 was never written. `remove(7)` writes -1 into slot 7, so the final `get(7)` reads -1.
