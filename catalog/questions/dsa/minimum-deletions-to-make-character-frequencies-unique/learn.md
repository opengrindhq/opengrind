## Pattern

Count first, then fix the clashes in one pass over the counts, biggest first.

## Key insight

Only the counts matter. A count that is already taken can stay where it is, so settle the big counts first. Each count that clashes drops to the nearest free number below it, and every step down costs one deletion.

## Questions that lead there

1. Two letters that appear the same number of times are a problem. How would you find those letters?
2. Forget the letters for a moment. What does the list of counts look like?
3. If two counts clash, which one can you change, and does it matter which one you pick?
4. Suppose you handle a small count first. Could a bigger count then be forced to move?
5. What happens when a count drops to zero? Does the letter still clash with anything?
6. So what order should the counts be handled in, and what does each step cost?

## Traps

- **Lowering once.** Ask whether the new count can already belong to someone else. Let them run `three-pairs`.
- **Counting zero as taken.** Ask what a letter with no characters left still blocks. Let them run `three-singles`.

## Prerequisites

- Counting how often each item appears.
- Sorting a short list.
- Sets for checking whether a value is already used.
