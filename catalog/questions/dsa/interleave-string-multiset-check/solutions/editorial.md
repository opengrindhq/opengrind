## Sort and compare

Put the letters of `a` and `b` together and sort them. Sort `c` too. If the two sorted strings match, `c` uses the same letters the same number of times, so the answer is YES. Otherwise it is NO.

This is simple and correct. Sorting costs O(n log n) time and O(n) space, where n is the total length of the three strings. That is more work than the problem needs.

## Count the letters

Keep 26 counters, one for each letter. Add 1 for every letter of `a` and every letter of `b`. Then take 1 away for every letter of `c`.

If `c` is missing a letter, that letter's counter stays above zero. If `c` has an extra letter, its counter drops below zero. Either way, some counter is not zero. If every counter ends at zero, the letters match exactly.

On the first example, `a = AB`, `b = CD` and `c = DBCA`:

| Step | A | B | C | D |
|---|---|---|---|---|
| after `a` and `b` (AB and CD) | 1 | 1 | 1 | 1 |
| after `c` (DBCA) | 0 | 0 | 0 | 0 |

All counters are zero, so the answer is YES.

Each letter is handled with constant work, so the time is O(n), where n is the total length of the three strings. The space is O(1), because there are only 26 counters whatever the input size.
