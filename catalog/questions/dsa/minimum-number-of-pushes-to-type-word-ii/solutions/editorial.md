## Sort the letter counts, give the busiest letters the cheapest presses

A letter costs the same number of presses every time it is typed. Its cost depends only on its place on its key. With eight keys, the first eight letters on the keys cost one press, the next eight cost two, and so on.

So the busiest letters should take the cheapest places. Count how often each of the 26 letters appears, sort the counts from largest to smallest, and add up each count times its press cost. Swapping a busier letter into a dearer place never helps, so this total is the least possible.

On the example `word = "mississippi"`, the counts are i: 4, s: 4, p: 2, m: 1, and the other letters are 0.

| Rank | Letter | Count | Presses | Total |
|---|---|---|---|---|
| 0 | i | 4 | 1 | 4 |
| 1 | s | 4 | 1 | 4 |
| 2 | p | 2 | 1 | 2 |
| 3 | m | 1 | 1 | 1 |

The total is 11. Counting takes O(n) time, and sorting 26 counts is a fixed cost, so the whole approach is O(n) time and O(1) extra space.

Sorting the counts smallest first, or handing out the cheap places in alphabetical order, can give a larger total.
