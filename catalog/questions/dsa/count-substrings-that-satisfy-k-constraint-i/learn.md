## Pattern

Sliding window, with one window for each limit. For every end, count the good starts with one subtraction.

## Key insight

Growing a substring to the left only adds zeros and ones. So the good starts for each end form one block, and it begins at the smaller of the two edges.

## Questions that lead there

1. Show `question`. Is the whole string good? Which count would have to change?
2. How would you count the good substrings with no cleverness at all? Show `every-substring`, then step through it.
3. In row 0, why does the rest of the row stay red after the first red cell?
4. How many substrings does a string of 100,000 characters have?
5. Now read the finished grid down a column. What is the same about all the substrings in it? Where are the green cells?
6. Fix the end and move the start left. Can the number of zeros go down? Can the number of ones?
7. How far left can the start go with at most `k` zeros? And with at most `k` ones?
8. A substring needs only one limit. So which of the two places is the first good start? Show `two-edges`, then step through it.
9. When the next character joins, can either edge move back to the left?
10. How many starts are there from the first good one up to the end?

## Traps

- **Asking for both limits at once.** Ask whether three ones in a row have too many of both when k is 1. Let them run `three-ones`. Taking the larger edge returns 3, not 6.
- **Adding 1 for each end.** Ask how many good substrings end at place 1 of the first example. Let them run `example-1`: it returns 4, not 9.
- **Moving an edge when the count equals k.** At most k allows exactly k. Let them run `alternating-short`: it returns 4, not 9.
- **Counting equal substrings once.** Let them run `example-3`: there are 4 different substrings, but 10 places.

## Prerequisites

- Arrays, strings and a single pass over them.
- Running counts: the count inside a stretch is one subtraction.
