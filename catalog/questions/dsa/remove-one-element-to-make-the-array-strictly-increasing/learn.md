## Pattern

Find the first local problem in a list, then test the few choices that could fix it, each with one pass.

## Key insight

The first place where the list fails to rise pins down the fix. Any deletion that leaves that pair side by side keeps the break, so the deletion must be one of the two numbers in it.

## Questions that lead there

1. Where is the first place the list stops rising, and which two numbers are there?
2. If you delete a number far from that pair, what is still side by side?
3. Which of the two numbers could be the one to go?
4. Does one dip anywhere in the list always fix with one deletion?

## Traps

- **Always deleting the right-hand number.** Ask: "Which of the two numbers is actually too big?" Let them run `drop-the-first`.
- **Counting the dips.** Ask whether one place where the list falls is always fixable. Let them run `two-dips`.

## Prerequisites

- Comparing neighbours in a list.
- Writing a check that skips one index.
