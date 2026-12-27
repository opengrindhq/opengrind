## Pattern

Two passes over an array: one from the right prepares the smallest value to come, one from the left carries the biggest value so far.

## Key insight

An index passes exactly when the biggest value before it is below it and the smallest value after it is above it. Two numbers replace a look at every other element.

## Questions that lead there

1. Show `question`. What makes the 4 a pivot? Why isn't the 3 one?
2. How would you test one index with no cleverness at all? How many looks is that for 100,000 values?
3. Show `two-numbers` up to the two sides. Which single value on the left could spoil this index? Which one on the right? Now show the two that decide.
4. Move one index to the right. How does the biggest value before you change?
5. Can a walk from the left know the smallest value still to come? Which direction would know it?
6. Show `from-the-right`, then step through it. Why is one comparison enough to fill each box?
7. Which box holds the smallest value after index `i`, and why isn't it box `i`?
8. Show `walk`, then step through it. Before each step, ask which side will fail.
9. Why can we stop at the first index that passes?

## Traps

- **Checking only the next element on the right.** Ask: "What do you know about the values further right?" Let them run `middle-pivot`.
- **Checking only the left side.** The first index always passes that. Let them run `prefix-only-trap`.
- **Returning the last pivot.** Ask what happens when every element is one. Let them run `ascending-run`.
- **Starting the biggest value at 0.** Ask what the smallest allowed value is. Let them run `negative-mix`.
- **No extra box at the end.** Ask what the last index reads for its right side. Let them run `last-is-pivot`.

## Prerequisites

- Arrays and loops in both directions.
- Keeping a running maximum or minimum during a loop.
