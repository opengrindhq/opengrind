## Pattern

A single pass that compares each item with the one before it, after turning both into the form that matters.

## Key insight

A switch depends only on two neighbouring letters. Put both in lowercase, so a capital and its small letter look the same, and count the pairs that still differ.

## Questions that lead there

1. Show `question`. Which letter can never be a switch, and why?
2. Look at `x` and then `X`. Did the finger move to another key?
3. How could you name a key so that `x` and `X` get the same name?
4. Say every letter's key is written in a row. What does a switch look like in that row? Show `key-row`, then step through it.
5. How much extra space does that row take for a string of n letters?
6. To judge one pair, which keys from the row do you need? Which can you forget?
7. So what does the loop do at each position? Show `two-keys`, then step through it.
8. What would happen if we compared the letters exactly as typed? Show `case-kept`, then step through it.
9. If the user types `xyxyxy`, how many keys are used, and how many switches are there?

## Traps

- **Comparing the letters as typed.** Ask: "Which key types a capital X?" Let them run `trap-case-only`.
- **Counting different keys.** Ask: "What if the user goes back to a key they used before?" Let them run `alternating-keys`.
- **Counting the first letter.** Ask: "Which key did the finger come from?" Let them run `single-letter`.
- **Comparing the first letter with the last.** In Python, a loop that starts at 0 reads `s[-1]`, the last letter, and gives no error. Let them run `two-keys`.

## Prerequisites

- Looping over a string with an index.
- Turning a letter into lowercase in your language.
