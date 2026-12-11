## Rebuild the order, scanning for the next value

Turn each pair of neighbours inside a list into an arrow from the first value to the second, and count each value's incoming arrows. First, if some value of `nums` is in no list, return false: dropping it gives a shorter sequence.

Then place values one at a time. Each round, scan every unplaced value for those with no incoming arrows left. If two are free, either could go first, so two shortest orders exist: return false. Otherwise place the one free value and remove its outgoing arrows.

This is correct, but each round scans all `n` values: `O(n^2 + L)` time, where `L` is the total length of the lists, and `O(n + L)` space. It is too slow for the largest inputs.

## Check each neighbouring pair of nums

Collect every pair of neighbours stated in some list into a set. Return true when every value of `nums` is in some list and every neighbouring pair of `nums` is in the set.

Why it works: a list is a subsequence of `nums`, so if two neighbours of `nums` are never stated as a pair, no list holds both of them. Swapping them keeps every list, so `nums` is not the only order. If every pair is stated, any order of all `n` values must keep each pair, and they chain into `nums`. `O(n + L)` time and space.

## Rebuild the order, keeping a queue of free values

Build the same arrows and counts. Keep a queue of values with no incoming arrows left. If the queue ever holds more than one value, return false. Otherwise take its one value, remove its arrows, and add any value whose count drops to zero. Return true when all `n` values were placed. Each value and each arrow is handled once: `O(n + L)` time and space. The one order found must be `nums`, since `nums` keeps every list.

On the first example, `nums = [2, 4, 1, 3]` and `sequences = [[2, 4, 1], [1, 3]]`. The arrows are 2 to 4, 4 to 1 and 1 to 3. Only 2 starts with no incoming arrows.

| Queue | Take | Counts that drop to zero | Placed so far |
|---|---|---|---|
| [2] | 2 | 4 | 2 |
| [4] | 4 | 1 | 2, 4 |
| [1] | 1 | 3 | 2, 4, 1 |
| [3] | 3 | none | 2, 4, 1, 3 |

The queue held one value at every step and all 4 values were placed, so the answer is true.
