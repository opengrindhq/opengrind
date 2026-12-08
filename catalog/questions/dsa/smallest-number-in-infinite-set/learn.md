## Pattern

A set that is almost everything. Store only the exceptions: the numbers that were taken out and then put back.

## Key insight

Every number below a counter has been taken out, so the only numbers still in the set below the counter are the ones put back. A counter for the next untouched number plus a min-heap of the numbers put back gives the answer to each call.

## Questions that lead there

1. Can you store the whole infinite set? What part of it actually changes?
2. After some pops, which numbers are still in the set below the next untouched number?
3. When pop_smallest is called, which of the numbers put back should come out first?
4. What happens if the same number is put back twice? How do you stop it from being stored twice?
5. What does a number put back after it came out have to do with your record of the numbers put back?

## Traps

- **Putting back a number twice.** Ask what it means for a number to be in the set twice. Let them run `repeated-add-back`.
- **Taking the largest number put back.** Ask which of two numbers put back should come out first. Let them run `trap-largest-back`.
- **Storing a number that never left.** Ask whether a number that was never taken out needs storing. Let them run `all-equal-adds`.
- **Forgetting a number has come back out.** Ask whether a number that came out can be put back later. Let them run `stale-mark-trap`.

## Prerequisites

- Priority queues, or a heap in your language.
- Using a set for a quick membership check.
