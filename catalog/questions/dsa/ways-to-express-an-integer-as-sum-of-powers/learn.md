## Pattern

Counting sets that make a total, a form of dynamic programming called the 0/1 knapsack. Keep how many sets make each total, and add one number at a time.

## Key insight

Every set that makes a total either leaves the new number out or takes it. So the new count for a total is its old count, plus the old count for that total minus the number's power.

## Questions that lead there

1. Show `question`. Which numbers could be in a set that makes 10? Can you find one such set?
2. How would you count the sets with no cleverness at all? Show `choices`, then step through it. When can a path stop early?
3. What does one more number that fits do to the number of paths?
4. Say `x` is 1, and 2 sets make 3. Now a 4 arrives. What do you know about total 7, without listing any set?
5. With no numbers at all, which totals can you make, and in how many ways?
6. Now add a number. Which two old counts make the new count for a total? Show `counts`, then step through it.
7. Can a set be in both of those counts, or in neither?
8. Each row reads only the one above. If you keep a single row, which old count must not have changed yet?
9. So in which order do you visit the totals? Show `down`, then step through it. Is the blue box ever an orange one?
10. What happens in the other order? Show `up`, then step through it.
11. Which number is the last one to add?

## Traps

- **Using a number twice.** Ask: "Has this number already changed the box you are reading?" Let them run `three-linear`.
- **Stopping one number early.** A power equal to n makes a set on its own. Let them run `perfect-square-trap`.
- **Forgetting the empty set.** If total 0 starts at 0, every count stays 0. Let them run `single-one`.
- **Huge counts.** Ask: "Can the count fit in a 32-bit integer when n is 300?" Let them run `linear-at-limit`.

## Prerequisites

- Arrays and nested loops.
- Recursion, for the version that tries every set.
- Taking a sum modulo a number.
