## Match each letter to a free letter

Go through `s` one letter at a time. For each letter, scan `t` for a matching letter that is still free, and mark it used. Every letter of `t` that stays unmatched has to be changed, and one change is enough for each.

This is correct, but each search can run across all of `t`. With 50,000 letters and mismatches late in the string, that is billions of comparisons, far too many.

## Count letters and sum the surplus

Only the number of each letter matters, so count them. Keep 26 tallies. For each letter of `s`, add one to its tally. For each letter of `t`, subtract one.

A positive tally means `s` has more of that letter than `t` does, so `t` needs that many more of it. Each step can turn one unwanted letter of `t` into a missing one, so the answer is the sum of the positive tallies.

Take the third example, `s = "hello"` and `t = "world"`. After the tallies, `h` is +1, `e` is +1, `l` is +1, `o` is 0, and `w`, `r` and `d` are -1 each. The positive tallies add to 3, which matches the answer.

Each letter is read once and the tally array has a fixed size, so the work is O(n) time and O(1) space.
