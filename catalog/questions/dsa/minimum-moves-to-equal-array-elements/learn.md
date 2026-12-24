## Pattern

Look at a move from the other side: raising all but one is the same as lowering that one against the rest. Then one pass gives the count.

## Key insight

A move brings the left-out element one unit closer to the smallest, and leaves every other gap as it was. So the fewest moves are the gaps above the smallest element, added up.

## Questions that lead there

1. Show `question`. What does one move do to these columns?
2. You want them level. Which element would you leave out first, and why?
3. Show `play-moves` at its start. What do the orange blocks measure?
4. Step once. Every element but one went up, and so did the smallest. Whose gap changed, and by how much?
5. Step through the rest. How many blocks come off in each move?
6. What happens to the gaps if you leave out the smallest element instead?
7. So how could you know the number of moves before playing any?
8. How would you count all the orange blocks in one pass? Show `take-off-base`, then step through it.
9. What does the level part stand for, and why is it `n` times the smallest?
10. Does the same sum hold when the smallest element is negative? Try `example-2`.

## Traps

- **Measuring up to the largest element.** Ask: "Does the left-out element rise or fall against the rest?" Let them run `raise-to-max-trap`.
- **Subtracting the smallest one time too few.** The smallest element is in the total too, so all the elements count. Let them run `one-less-min-trap`, then `single-value`.
- **Starting the smallest value at 0.** With only positive elements it stays 0, and nothing is taken off. Let them run `example-1`.

## Prerequisites

- A sum and a smallest value over an array in one pass.
- Saying what a move changes between two elements, and not only what it does to each.
