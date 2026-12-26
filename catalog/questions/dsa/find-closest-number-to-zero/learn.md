## Pattern

One scan that keeps the best so far. The numbers are compared by their distance from zero, not by their own size.

## Key insight

A number that loses once can never be the answer, because the number that beat it is still in the list. So the best so far is the only number to remember. Closer wins, and in a tie the larger wins.

## Questions that lead there

1. Show `question`. Which number is closest to zero? How did you measure it?
2. The smallest number in that list is -8. Why isn't it the answer?
3. You could check each number against every other. About how many comparisons is that for 1,000 numbers?
4. Once a number has lost to another, can it still be the answer? Why not?
5. So what do you need to remember as you read the list?
6. Show `scan` at its start, then step through it. Before each step, ask: is the next number inside the band, on its edge or outside?
7. At the last step, 2 lands on the edge. Which number should be the best now, and what rule says so?
8. Show `outside` and step through it. Why does the band never move?
9. Show `tie-kept-first`. This version replaces the best only with a closer number. What does it return, and why is that wrong?
10. What should the best be before any number is read? What goes wrong if it is 0?

## Traps

- **Keeping the first of a tie.** Ask: "What happens when the larger number of a tie comes later?" Let them run `tie-with-zero-free-list`.
- **Keeping the smaller of a tie.** Ask: "Which number of a tie does the statement want?" Let them run `pair-plus-minus`.
- **Starting the best at 0.** Ask: "What does your code return when no number is 0?" Let them run `one-value`.

## Prerequisites

- Looping over a list and keeping the best so far.
- Working out how far a negative number is from zero.
