## Search every string the moves can reach

Start from `start` and try every allowed swap: an `X` followed by an `L` becomes an `L` followed by an `X`, and an `R` followed by an `X` becomes an `X` followed by an `R`. Keep a set of strings already seen, so the search does not loop. If `result` ever comes up, the answer is true; if the search runs out of new strings, it is false.

This is correct, since it tries every reachable string. But the number of reachable strings grows very fast with the length, so this is only practical for short strings. Real code should not use it for ten thousand characters.

## Match the letters in order

Two facts decide the answer. A swap only ever exchanges an `X` with a letter, so the `L` and `R` letters never pass one another and keep their order. And each letter has a fixed direction: an `L` may only move left, and an `R` may only move right.

So walk both strings with one index each, skipping `X` characters. Each time both indices land on a letter, the two letters must be the same. If it is an `L`, its index in `start` must be at least its index in `result`, since it can only move left. If it is an `R`, its index in `start` must be at most its index in `result`. Then move both indices on. When one string runs out, the other must have run out too.

On the first example, `start = "XXLR"` and `result = "LXXR"`:

| Start index | Start letter | Result index | Result letter | Check |
|---|---|---|---|---|
| 2 | L | 0 | L | the L moves left from 2 to 0, which is allowed |
| 3 | R | 3 | R | the R stays where it is, which is allowed |

Both strings run out together, so the answer is true.

Each index only moves forward, so the work is O(n) time and O(1) extra space.
