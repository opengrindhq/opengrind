## Pattern

Counting subset sums, a form of dynamic programming. Keep how many ways the values so far make each total, and add one value at a time.

## Key insight

Every subset that makes a total `s` either leaves the new value out or takes it. So the new count for `s` is the old count for `s` plus the old count for `s` minus the value.

## Questions that lead there

1. Show `question`. Can you find one subset that makes the target? Is there another?
2. How would you count them with no cleverness at all? Show `every-choice`, then step through it. What does one more value do to the number of columns?
3. In that picture, why do two columns with the same values both count?
4. Say 40 subsets make 7, and a new 5 arrives. What do you know about total 12, without listing any of them?
5. With no values at all, which totals can you make, and in how many ways?
6. Now add a value. Which two old counts make the new count for a total? Show `counts`, then step through it.
7. Can a subset be in both of those counts, or in neither?
8. Each row reads only the one above. If you keep a single row, which old count must not have changed yet?
9. So in which order do you visit the totals? Show `down`, then step through it.
10. What happens in the other order? Show `up`, then step through it.

## Traps

- **Merging equal values.** Ask: "Are two 2s at different positions the same subset?" Let them run `duplicates-trap`.
- **Using a value twice.** Ask: "Has this value already changed the box you are reading?" Let them run `reuse-trap`.
- **Forgetting the empty choice.** If total 0 starts at 0, every count stays 0. Let them run `single-hit`.
- **Huge counts.** Ask: "Can the count fit in a 64-bit integer at 100 values?" Let them run `large-ones`.

## Prerequisites

- Arrays and nested loops.
- Working out a count from smaller counts.
- Taking a sum modulo a number.
