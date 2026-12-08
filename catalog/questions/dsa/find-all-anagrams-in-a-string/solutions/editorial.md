## Sort each stretch and compare

For each starting index, take the stretch of `s` that is `len(p)` letters long, sort it, and compare it with the sorted `p`. Two strings are anagrams exactly when their sorted forms match, so this is correct. But each stretch is sorted from scratch, and there are up to 30,000 of them: O(n · m log m) time, O(m) space.

## Count the letters of each stretch

Instead of sorting, count the letters of each stretch and compare the counts with those of `p`. This avoids the sort, but the stretch is counted again from its first letter every time it moves. It's O(n · m) time and O(m) space.

## Slide one window, update two counts

Keep two counts with 26 slots each, one for `p` and one for the current stretch. Move the stretch one place to the right: add the letter that enters, remove the letter that leaves, and compare. Only two counts change per step, so the comparison stays cheap. O(n) time and O(1) space, because the alphabet has a fixed size.

Walk through `s = "ccaaacc"`, `p = "ca"`, so each stretch is two letters long and the needed counts are one `a` and one `c`:

| Index | Stretch | Counts after the move | Match? |
|---|---|---|---|
| 0 | cc | c=2 | no |
| 1 | ca | a=1, c=1 | yes, record 1 |
| 2 | aa | a=2 | no |
| 3 | aa | a=2 | no |
| 4 | ac | a=1, c=1 | yes, record 4 |
| 5 | cc | c=2 | no |

The answer is `[1, 4]`.
