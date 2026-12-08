## Key each string by its steps

Shifting a string moves every letter by the same amount, wrapping around from `z` to `a`. So the step between any two positions, measured with wrap-around, stays the same. Measure every letter's step from the first letter, and two strings are shifts of each other exactly when those measurements match.

For each string, compute the key: the step from its first letter to each letter, taken modulo 26. Put each string into a group keyed by that tuple. Strings with different lengths have different keys, so they never mix.

Walk-through on `ab`, `yz`, `ba` and `az`:

| String | Steps from first letter | Key |
|---|---|---|
| ab | 0, 1 | (0, 1) |
| yz | 0, (z - y) mod 26 = 1 | (0, 1) |
| ba | 0, (a - b) mod 26 = 25 | (0, 25) |
| az | 0, (z - a) mod 26 = 25 | (0, 25) |

So the groups are `ab` with `yz`, and `ba` with `az`. The answer, in either order, is those two groups.

Each character is read once while building keys, so the time is O(total length), and the dictionary holds the same amount of data.

Comparing every pair of strings by trying all 26 shifts also finds the answer. At these limits that runs fast enough, but it repeats the same work for every pair, while the key needs one pass.
