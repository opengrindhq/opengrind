## Pattern

Subset sum, a form of 0/1 knapsack: dynamic programming over the weights a pile can have, with each stone used at most once.

## Key insight

Every order of smashes leaves the gap between two piles of the stones, and the smallest gap can always be reached. So the smashing turns into a split. The gap depends only on a pile's weight, so one mark for each weight covers every pile that has it.

## Questions that lead there

1. Show `question`. Follow one stone through all the smashes. In the end, what can have happened to its weight?
2. So what does the last stone's weight say about two groups of the stones?
3. Now go the other way. Share the stones between two piles and only smash across. What does one smash do to the gap? Show `smashes`, then go through it.
4. How would you find the best split with no cleverness at all? Show `every-split`, then step through it. Why does the second half repeat?
5. How many splits is that for 30 stones? How many different weights can a pile have?
6. A new stone can stay out or go in. What does each choice do to the weights we had? Show `weights`, then step through it.
7. In the last row, which mark gives the smallest gap? Let them say, then step through `closest`.
8. Each row reads only the one above. Could a single row do? Which weights should we visit first? Let them guess, then step through `upward`, then `downward`.

## Traps

- **Smashing the two heaviest every time.** Ask whether the two heaviest stones may belong in the same pile. Let them run `smash-trap`.
- **Putting each stone on the lighter pile, heaviest first.** Ask whether that always gives the most even split. Let them run `pile-trap`.
- **Visiting the weights from light to heavy.** Ask which stone marked the weight they just read. Step through the picture that goes up, then let them run `reuse-small`.
- **Returning the lighter pile's weight.** Ask what the last stone weighs once both piles are known. Let them run `two-unequal`.
- **A single stone.** Ask what the answer is when nothing can be smashed. Let them run `single-stone`.

## Prerequisites

- Lists and nested loops.
- A list of true and false marks, indexed by a weight.
- The idea of a greedy choice, and that it can fail.
