## Pattern

Cut the list from the left: the best answer for a prefix is built from the best answer for a shorter prefix.

## Key insight

The last group of any cut starts somewhere. Whatever comes before it is a shorter prefix cut into one fewer group, so its best score can be looked up instead of recomputed. Filling a table row by row, one group count at a time, gives the answer.

## Questions that lead there

1. If you already know the best cut of a prefix, what does the last group look like?
2. What do you need to know about the part before that last group?
3. Does splitting a group ever make the score worse? What does that say about using exactly k groups?
4. How can you get the average of any run of elements quickly?
5. What order should the table be filled in, so each entry uses only finished values?

## Traps

- **Taking the largest values alone.** Let them run `peak-in-middle`. Ask whether the groups must be runs of neighbours.
- **Equal lengths.** Let them run `uneven-cut`. Ask whether a group of one can ever score better than a longer one.

## Prerequisites

- Prefix sums, and how to get a range sum from them.
- Two-dimensional tables, and filling them in a sensible order.
- Floating-point averages, and when a tolerance is needed.
