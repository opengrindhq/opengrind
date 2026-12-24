## Pattern

Two pointers from opposite ends. It is a palindrome check with a twist: each digit must match the turned form of the digit at the other end, not the digit itself.

## Key insight

A half turn carries each digit to the opposite place and turns it. So you know which digit it will be compared with, and you can compare the two at once. The turned number never has to be written down.

## Questions that lead there

1. Show `question`. Which digits can be turned at all, and what does each one become?
2. When the page is turned, where does the first digit end up? And the last?
3. How would you write the turned number down, digit by digit? Show `write-it-out`, then step through it.
4. What does that copy cost for a number of `n` digits?
5. Before you write anything, do you already know which digit the first one will be compared with?
6. So what can you check with nothing written down? Show `pair-ends`, then step through it.
7. The digit at `lo` turned into the digit at `hi`. Why is there no need to check the other way round?
8. `num` has an odd number of digits. Where does the middle one land, and what must it turn into? Show `middle-skipped`, a version that never looks at it.
9. What does the check do with a digit that can't be turned, such as 2?
10. 1661 reads the same backwards. Is that enough? Show `inner-pair-fails`.

## Traps

- **Skipping the middle digit.** Ask: "Which digits does your loop never look at?" Let them run `single-two`, then `middle-two`.
- **Only checking that every digit can be turned.** Ask: "What does 16 read after the turn?" Let them run `digits-only-trap`.
- **Treating it as a plain palindrome.** Ask what a 6 looks like once it is turned over. Let them run `same-backwards`, then `self-map-trap`.

## Prerequisites

- Walking a string from both ends with two indices.
- Looking up a value in a small table, such as a dictionary or a switch.
