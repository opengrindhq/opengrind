## Try every edit

Check the lengths first. Two strings whose lengths differ by more than one can't be one edit apart, so the answer is `false` at once.

Otherwise, try every position where the edit could be. If the lengths match, try replacing each position of `s` and compare the rest. If `t` is one longer, try inserting into `s` at each position, which is the same as dropping one character from `t`. Each candidate is checked one character at a time. This is correct, but for 10,000 characters there are about 10,000 candidates, and each one costs up to 10,000 character checks: O(n²) time, O(1) space.

## Walk to the first mismatch

Make `s` the shorter string, or the same length. Walk both strings from the front until the first position where they differ. Before that point they agree, so the one edit, if there is one, must happen right there.

- If the walk reaches the end of `s`, the strings agree all the way. They are one edit apart only if `t` has one extra character at the end.
- If the lengths match, skip the mismatch in both strings and compare what is left.
- If `t` is one longer, skip the mismatch in `t` only and compare what is left of both.

Take example-1, `s` = "Rust2" and `t` = "Rust". Swap them so the shorter string comes first: `s` = "Rust" and `t` = "Rust2". The walk matches all four characters of `s`, so it reaches the end. `t` has one extra character (5 = 4 + 1), so the answer is `true`: the 2 was deleted.

Each character is read a constant number of times: O(n) time and O(1) extra space.
