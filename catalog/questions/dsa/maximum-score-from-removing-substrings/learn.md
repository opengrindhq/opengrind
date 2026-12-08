## Pattern

A greedy choice on a string of pairs. Find the more valuable pair, remove as many of it as possible, then remove the other pair from what is left. A stack does each scan in one pass.

## Key insight

Removing the more valuable pair first never costs you. Any removal of the cheaper pair uses up letters that the valuable pair could have used, and the valuable pair is worth more. Once no valuable pair is left, the letters that remain are all of one arrangement, so the cheaper pair can be removed as often as it appears.

## Questions that lead there

1. If one pair is worth more, which pair should you remove first?
2. After you remove a pair, can a new pair appear across the gap?
3. Once no valuable pair is left, what does the rest of the string look like?
4. How can one pass over the string find matching neighbours, without searching again each time?
5. Does removing the valuable pair ever stop you from scoring well with the cheaper one?

## Traps

- **Always removing the same pair first.** Ask: "What if the other pair is worth more?" Let them run `higher-pair-later`.
- **Stopping after one scan.** Ask: "Can a removal in the first scan leave a new pair for the second?" Let them run `second-pass-needed`.

## Prerequisites

- Stacks: push, pop, and reading the top.
- Greedy choices and why a locally best step can be safe.
