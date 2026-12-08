## Pattern

Compare candidates that start at different places, and drop whole runs of them at once when a mismatch shows they cannot win.

## Key insight

The answer is a tail of the string. When two starts match for a while and then differ, the start with the smaller letter at the mismatch loses, and so does every start it has matched. The pointers only move forward, so the total work stays linear.

## Questions that lead there

1. How many substrings does a string of 400,000 letters have?
2. Which substrings can be the answer? Is it always a tail?
3. Take two starts. What happens when their letters first differ?
4. If the start with the smaller letter loses, which other starts lose with it?
5. Can either pointer ever need to move back?

## Traps

- **First copy of the largest letter.** Ask what follows that copy. Let them run `first-max-trap`.
- **Last copy of the largest letter.** Ask what can come after the last copy. Let them run `last-max-trap`.
- **Jumping one place short.** Ask: "After the challenger wins, which starts has it beaten, and where should the best start land?" Let them run `off-by-one-jump`.
- **Comparing the first letters only.** Ask what happens when two starts share their first letters. Let them run `nested-start`.

## Prerequisites

- Comparing strings letter by letter, and what a prefix means.
- Two pointers that move in the same direction.
