## Pattern

One pass over each list, carrying a little state: whether a 10 was knocked down in one of the last two turns.

## Key insight

A turn's score depends only on the two turns before it, and only for the same player. Score each player in one pass, then compare the totals at the end.

## Questions that lead there

1. For one player, which earlier turns can change the score of turn i?
2. How far back does a strike still count?
3. What do you need to remember about earlier turns as you move forward?
4. Once both totals are known, what should the answer be when they match?

## Traps

- **Looking only one turn back.** Ask: "Does a strike two turns back still double the turn?" Let them run `two-turns-back-trap`.
- **Calling a tie a win.** Ask: "What should the answer be when the totals are equal?" Let them run `draw-trap`.
- **A tie with strikes.** Equal totals come out of identical games too. Let them run `tie-with-strikes`.

## Prerequisites

- A loop with an index, and looking back at earlier items in a list.
- Comparing two totals and choosing one of three answers.
