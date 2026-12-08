## Pattern

Spreading out copies of the same item so that no two sit next to each other, by filling the places in a fixed order.

## Key insight

A letter can take at most half the places, rounded up. So the most common letter has to be placed first, into the spaced-out places, and the rest of the letters follow in order without ever meeting themselves.

## Questions that lead there

1. Which two letters must never be next to each other? Which letter is the hardest to keep apart?
2. How many places can one letter use, at most, in a row of n places?
3. If one letter has too many copies, what does that tell you about the answer?
4. If the counts are fine, where should the most common letter's copies go first?
5. Once the most common letter is placed, does the order of the other letters matter?

## Traps

- **Sorting and interleaving halves.** Ask what happens to letters that sit near the middle of the sorted string. Let them run `halves-trap`.
- **Taking the smallest letter first.** Ask what the last copies of a common letter can still do. Let them run `alphabet-trap`.
- **Forgetting the empty answer.** Ask what should come back when the most common letter is too common. Let them run `two-a`.

## Prerequisites

- Counting letters with a table or a map.
- Filling a list at positions with a step, such as every other position.
- Why a greedy step that looks sensible can leave nothing for later.
