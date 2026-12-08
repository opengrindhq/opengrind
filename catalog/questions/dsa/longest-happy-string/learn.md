## Pattern

Build a sequence one step at a time, and at each step take the option that uses up the most of what is left, as long as the rule still holds.

## Key insight

Only the last two letters limit the next one. When the most plentiful letter is blocked, the next most plentiful letter is still safe to use, and taking the largest allowed pile at every step keeps the most copies available for later.

## Questions that lead there

1. Suppose you always add the letter you have the most of. What goes wrong after a while?
2. What does it take to block a letter at the next step?
3. When the top letter is blocked, what should you do instead of stopping?
4. Is a pair of equal letters allowed? What about three?
5. If you take the largest allowed pile each time, can a smaller pile ever be needed later more than it would have been?

## Traps

- **Stopping at the blocked letter.** Ask what the string should do when its favourite letter can't go in. Let them run `switch-needed`.
- **Forbidding pairs.** Ask whether two equal letters in a row are allowed. Let them run `lone-pair`.
- **Only one separator.** Ask how many b's a long run of a's needs. Let them run `tight-a`.

## Prerequisites

- Counting and comparing piles of letters.
- Building a string by appending.
- Checking the last two characters of a string.
