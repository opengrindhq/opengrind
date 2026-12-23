## Pattern

Dynamic programming over lengths. Decide only the first piece, and what is left is the same question on a shorter rod.

## Key insight

A rod makes the price of its first piece plus the most the rest can make. The rest is always shorter, so if we work out the shortest rods first, its answer is already known.

## Questions that lead there

1. Show `question`. What are all the ways to cut a 3-inch rod?
2. Is it always right to sell the piece with the best price per inch? Can you find prices where it isn't?
3. If no length is safe to sell first, what do you have to try?
4. After the first piece is sold, what question is left?
5. Show `tries` and step through it. At each step, what does the first piece add, and what does the rest make? Which rod is worked out twice? What does that suggest?
6. If you keep one answer for each length, which lengths should you work out first, and why?
7. Show `order` and step through it. Which box does the arrow start from? Why is it always final by then?
8. Box 2 says 6, but a 2-inch piece sells for 5. Why, and which of the two do we add for 2 inches of rest?
9. Where in the steps do we try not cutting at all?

## Traps

- **Taking the best price per inch.** Ask: "What do the inches left over sell for, and could you cut them again?" Let them run `ratio-trap`.
- **Trying only one cut.** Ask: "Can three small pieces beat any two?" Let them run `three-piece-trap`.
- **Forgetting the uncut rod.** Ask: "What if the best plan is not to cut?" Let them run `uncut-wins`.
- **Reading the wrong price.** The list starts at index 0, so a 1-inch piece reads index 0. Let them run `example-2`, a 1-inch rod.

## Prerequisites

- Lists and nested loops.
- Recursion: a function that solves a smaller copy of its own problem.
