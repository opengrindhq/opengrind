## Sort each block and compare

Two strings are rearrangements of each other exactly when their sorted forms are equal. So sort `s1` once. Then look at every block of `len(s1)` consecutive letters in `s2`, sort the block, and compare. If any block matches, return true.

There are `n - m + 1` blocks, and each sort costs about m log m, so the time is O(n × m log m). The space is O(m) for the sorted copies. This is correct, but every block is sorted from scratch even though neighbouring blocks share most of their letters. On the largest strings that repeated work adds up.

## Slide a tally of letters

Count the letters of `s1` in a tally of 26 slots. Keep a second tally for the current block. Start with the first block of length `m`. Each time the block moves one place right, add the letter that enters on the right and remove the letter that leaves on the left. Then compare the two tallies. Two tallies of 26 numbers are compared in constant time, so each step is constant work.

Walkthrough on `s1 = "cat"` and `s2 = "xtacy"`. The tally for `s1` has one each of c, a and t. The first block `xta` has one x, one t and one a, so it does not match. The block moves right: the letter `x` at the front leaves and the letter `c` enters, which gives the block `tac`. Its tally has one each of t, a and c, so the tallies match and the answer is true.

The time is O(n), since each letter enters and leaves the block once. The space is O(1), because both tallies have 26 slots whatever the input.
