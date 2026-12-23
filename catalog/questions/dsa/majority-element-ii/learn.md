## Pattern

Boyer-Moore majority vote with two candidates: one read where three different values leave together, then a count to confirm.

## Key insight

A value above a third has more copies than there can be trios of different values. If each trio takes at most one copy, a copy is always left.

## Questions that lead there

1. Show `question`. How many copies does a value need to pass a third of seven places? Can two values pass? Can three?
2. How would you find them with no cleverness at all? Show `count-all`, then step through it. How many reads does each value cost?
3. How can one walk count every value? Show `runs`, then step through it.
4. Can you skip the sort? Show `tally`, then step through it. How large can the map get?
5. Can we forget some values while we read? Show `trios` and take its first step. If three different values leave together, how many copies of 3 can they take?
6. How many trios fit into eight places? Take the last step. Why is a 3 always left?
7. When no more trios can leave, how many different values can still be there? So what do we need to remember?
8. Show `vote`, then step through it. Before each step, ask which rule applies and what the votes become.
9. The first candidate has 0 votes. Why is it safe to forget it?
10. The vote ends with 4 and 3. Are both answers? Show `confirm`, then step through it.

## Traps

- **Half the list.** Ask what part of the list a value has to pass. Let them run `third-not-half`.
- **One candidate only.** Ask whether two different values could both pass. Let them run `two-heavy`.
- **Skipping the second count.** Ask: "Is a candidate left at the end always an answer?" Let them run `no-answer`.
- **Exactly a third.** Ask whether three copies out of nine are enough. Let them run `exactly-a-third`.
- **Filling an empty place too early.** Ask what happens on `[1, 3, 2, 3]` if they check for an empty place before a match. Then let them run `example-2`.

## Prerequisites

- Counting values with a hash map.
- The one-candidate vote for a value above a half helps, but isn't needed.
