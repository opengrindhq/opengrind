## Pattern

Greedy after a sort. Line the works up by day1, breaking ties by day2, then give each work the earliest day that isn't before the last day given.

## Key insight

A later work only cares about the last day given. The earlier that day is, the more days stay open, so taking the earlier day whenever it is open never costs a later work.

## Questions that lead there

1. Show `question`. In which order do we read the works, and what must be true of the days you give?
2. How would you find the answer with no cleverness at all? How many ways is that for 30 works?
3. Show `days-left` at its first stage. Which of the two days would you give the first work?
4. Now show the days still open. Is there any day that is open after the later choice, but not after the earlier one?
5. Show the last stage. What happens to the next work in each case?
6. So what is the only thing you need to remember about the works already done?
7. Show `walk`, then step through it. When a work's day2 is closed, why do we never have to check its day1?
8. What if a work's day2 is the very day you gave last?
9. Two works share a day1, so either may go first. Does it matter which? Show `tie-order`, then step through it.
10. If one day2 in such a group is already closed, does the order of the group still matter?

## Traps

- **Leaving ties in input order.** Ask: "Both works have the same day1. Which one would you put first?" Let them run `tie-trap`.
- **Skipping the sort.** Ask in which order the days must not go backwards. Let them run `unsorted`.
- **Returning the largest day2.** Ask: "Can every work really have its earlier day?" Let them run `chain`.
- **Refusing to share a day.** The test is "not before", so an equal day is fine. Ask what the statement says about two works on one day. Let them run `all-equal`.

## Prerequisites

- Sorting pairs by one value, with ties broken by the other.
- A single pass that remembers one value.
- Saying why a greedy step is safe, at least informally.
