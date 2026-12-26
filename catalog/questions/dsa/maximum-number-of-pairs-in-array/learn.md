## Pattern

Count the copies of each value in one pass, then work out each value's share of the answer from its count alone.

## Key insight

Only equal values can pair, and any two copies of a value will do. So a value with `count` copies gives `count // 2` pairs and leaves `count % 2` copies over, wherever the copies stand in the list.

## Questions that lead there

1. Show `question`. What can a 4 pair with? Does it matter which 4, or where it stands?
2. How would you find each partner directly? How many comparisons could that take for 100 different values?
3. The answer is two numbers, not a list of pairs. So what is the least you need to know about each value?
4. Show `tally`, then step through it. Before each step, ask which count changes.
5. Show `closes`, then step through it. Before each step, ask whether this copy waits or makes a pair.
6. How do you get the number of pairs from a count? How do you know whether a copy is left over?
7. Show `split`, then step through it. Before each row, ask for its pairs and its leftover.
8. Show `neighbours`, then step through it. Which equal boxes does it never compare?
9. Could removing the pairs in another order change the answer? Why not?

## Traps

- **Comparing neighbours only.** Ask whether two equal values must stand side by side. Let them run `adjacent-trap`.
- **Counting a value that repeats as one pair.** Ask how many pairs six copies make. Let them run `six-twos`.
- **Dropping the odd copy.** Ask where the third copy of a value goes. Let them run `odd-triple`.

## Prerequisites

- Keeping a count for each value in a hash map, or in an array of counters.
- Whole-number division and the remainder.
