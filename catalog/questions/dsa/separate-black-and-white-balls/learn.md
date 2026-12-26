## Pattern

One scan that adds, for each item, how many earlier items it still has to get past. This is counting inversions when there are only two kinds of item.

## Key insight

A swap of two neighbours changes the order of those two balls and of no other pair. So one step fixes at most one out-of-order pair, a black ball anywhere to the left of a white one. The fewest steps is the number of those pairs. Each white ball is in one for every black ball on its left.

## Questions that lead there

1. Show the question picture. In the finished row, where does each colour stand?
2. What is the simplest way to get there? Show every-swap, then step through it. Which neighbours are worth swapping?
3. At each swap, how many cells of the grid turn green? Why can it never be two?
4. When the grid has no blank cell left, what does the row look like? So the fewest steps is a count of what?
5. Do we have to swap anything to count those pairs? Take one white ball. Which pairs is it in?
6. While reading the row once, what do you need to know when a white ball comes?
7. Show one-scan, then step through it. At each ball, ask what changes before the step shows it.
8. What does a white ball at the very start add? What about a black ball at the very end?
9. How big can the total get for 100,000 balls?

## Traps

- **Adding up each black ball's distance to the end.** Another black ball may already stand there. Let them run `black-white-black`, then show too-far.
- **Setting the count back to 0 after each white ball.** The black balls are still on the left of the next white ball. Let them run `block-then-two-white`, then show forgets.
- **Keeping the total in a 32-bit integer.** Half black then half white needs 2.5 billion steps. In C++ or Java, let them run `half-and-half`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a count and a total while you go.
