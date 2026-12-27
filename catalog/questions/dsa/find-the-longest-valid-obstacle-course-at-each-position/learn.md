## Pattern

Dynamic programming on a list, with a smaller state: for each course length, keep only the lowest height that can end it. A binary search places each new obstacle, and its place is its answer.

## Key insight

Of two courses of the same length, the one that ends lower can be followed by everything the other could, and more. So one height per length is enough. Those heights never go down as the length grows, so a new obstacle goes just after every height that is no taller than it.

## Questions that lead there

1. Show `question`. Pick the last obstacle. Which earlier ones could come just before it? Does the other 5 count?
2. If you knew the longest course ending at each earlier obstacle, how would you get the one ending here?
3. Show `ending-here`, then step through it. Before each step, ask which columns will turn green, and what the new length will be.
4. How many looks back is that for 100,000 obstacles?
5. When a new obstacle arrives, what does it need to know about a course: every obstacle in it, or less?
6. Show `lower-end` up to the two courses. Both have two obstacles. Which would you rather keep, and why? Now show the next obstacle.
7. So keep one height for each length. Can the height for length 3 be lower than the height for length 2? Why not?
8. Where does a new obstacle go among those heights, and what does that place tell you?
9. Show `staircase`, then step through it. Before each step, ask whether a step is added or lowered, and what the answer is. When a step is lowered, what did we lose?
10. How do you find the place without looking at every step?

## Traps

- **Forbidding equal heights.** Ask whether a 7 can follow a 7, and where the search should stop. Show equal-trap and step through it. Let them run `equal-heights-trap`.
- **Answering with the number of heights kept.** That is the longest course anywhere so far, not the one ending here. Let them run `example-2`.
- **Never lowering a height.** Ask what the second 4 changes for the 5 after it. Let them run `example-4`.
- **Starting again whenever the row steps down.** A course may skip obstacles. Ask what the last 5 can follow. Let them run `example-3`.
- **Looking back at every earlier obstacle.** It is correct but too slow. Let them run `large-random`.

## Prerequisites

- Lists and nested loops.
- Binary search for the first item larger than a value, in a sorted list.
