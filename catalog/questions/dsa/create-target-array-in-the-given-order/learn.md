## Pattern

Simulation: do each step exactly as stated, in the stated order, on a list that grows by one each time.

## Key insight

A position says where a value goes in, not where it ends up. Each new value moves everything from its position onward one place right. So follow the pairs from left to right, and the list always matches the target described so far.

## Questions that lead there

1. Show `question`. The first pair is 9 at position 0. Is 9 at position 0 in the finished target?
2. What does the target hold after the first pair? And after the second? Show `place-in-order`, then step through it.
3. When a value goes to a position that is taken, what happens to the value already there? And to the ones after it?
4. Before pair `i`, how many values are in the target? So can `index[i]` ever be past the end?
5. What if we write each value at its position and move nothing? Show `write-over`, then step through it.
6. Does it matter which pair goes first? Show `from-the-back`, then step through it.
7. Which pair makes the most values move? How many moves can 100 pairs need in all?

## Traps

- **Writing over a value instead of moving it.** Ask what happens to 7 when 8 also goes to position 0. Let them run `overwrite-trap`.
- **Reading the pairs from the back.** Ask which pair should be the last to go in. Let them run `reverse-front`.
- **Putting the value after the one at its position.** Ask where 8 should be when its position is 0. Let them run `overwrite-trap`.
- **Sorting the pairs by position first.** The pairs are 5, 9 and 1, at positions 0, 1 and 0. Ask where 9 is after 1 goes to the front. Let them run `mixed-ends`.

## Prerequisites

- Lists, and positions that count from 0.
- Why making room in the middle of a list moves every value after it.
