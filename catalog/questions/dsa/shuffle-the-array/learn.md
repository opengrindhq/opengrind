## Pattern

Two pointers that move the same way in step, one through each half of the array.

## Key insight

The two values of a pair are always n apart: one at index i, its partner at index n + i. So one loop over i finds both.

## Questions that lead there

1. Show `question`. Which value comes first in the answer, and which comes second?
2. At which index does the second half start?
3. What are the indexes of the first pair? And of the second pair?
4. How far apart are the two indexes in each pair? Does that ever change?
5. So if you know i, where is its partner?
6. How many turns does the loop need? Show `walk`, then step through it.
7. After turn i, how many slots of the answer are filled? Which two did this turn fill?
8. What if the partner started at the last index and moved left? Show `backwards`, then step through it.

## Traps

- **Reading the second half backwards.** Ask: "In the answer, what should follow the first value of the first half?" Let them run `second-group-trap`.
- **Sorting the values first.** Ask whether each value is still in the half it started in. Let them run `unsorted-small`.
- **Starting the second half one index late.** With only one pair, the partner is already past the end. Let them run `one-pair`.
- **Adding the partner first.** Ask which half goes first. Let them run `example-1`.

## Prerequisites

- Reading an array by index, counting from zero.
- A loop that builds a new list.
