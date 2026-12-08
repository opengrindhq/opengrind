## Pattern

Search over the letters still missing, where each choice removes a sticker's letters. Many paths lead to the same leftover, so remember the answer for each one.

## Key insight

Some sticker in any answer must cover the first missing letter, so only those stickers need trying. Two paths that leave the same missing letters have the same answer, so solve each leftover once.

## Questions that lead there

1. Which sticker has to cover the first missing letter? Could you skip it?
2. After you use that sticker, what is left, and is that a smaller version of the same question?
3. Two different sticker orders can leave the same letters. What does that mean for the work?
4. How many different leftovers can there be for a 15-letter target?
5. Where could you keep the answer for each leftover, so you never work one out twice?

## Traps

- **Taking the sticker that covers the most.** Ask: "After that pick, what is still missing, and how many stickers does that leave?" Let them run `greedy-trap`.
- **Taking the first sticker that helps.** Ask whether the first useful sticker always finishes soonest. Let them run `first-useful-trap`.
- **Forgetting that stickers can repeat.** Ask whether one sticker can be used twice. Let them run `reuse-needed`.
- **Missing letters.** Ask what the answer is when no sticker has a letter the target needs. Let them run `missing-letter`.

## Prerequisites

- Recursion, and turning a recursive search into one with stored answers.
- Counting letters with a map or an array of 26 counts.
