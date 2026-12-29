## Pattern

Hash map of counts: split a sum of four positions into two pairs, count one half, and look up the other.

## Key insight

Move the third number across: the pair before `c` must add up to `nums[d] - nums[c]`. If the pairs before `c` are already counted by their sum, one lookup finds every match for that `c` and `d`.

## Questions that lead there

1. Show `question`. Can you find four positions, in order, where the first three numbers add up to the fourth?
2. How would you count them all with no cleverness? Show `every-group`, then step through it.
3. Two groups there hold the same numbers. Why do both count?
4. How many groups does a list of 50 numbers have? What happens when the list gets twice as long?
5. Fix `c` and `d`. What must the numbers at `a` and `b` add up to?
6. Which pairs are allowed to be `a` and `b` for that `c`?
7. When `c` moves one position right, which pairs become allowed? Do the old ones change?
8. So what could you keep, and what would you look up? Show `sweep`, then step through it.
9. In `sweep`, the sum 7 finds nothing at one step and two groups at the next. Why was it worth keeping?
10. How many sums can the table hold, when every number is at most 100?

## Traps

- **Counting numbers, not positions.** A set of matching numbers keeps one copy of groups that differ only in position. Let them run `repeat-trap`.
- **Adding the pairs that end at c too early.** Then c is also used as b. Ask which positions a pair in the table may use. Let them run `min-ones`.
- **Adding pairs too late.** Leaving out the pair that ends just before c misses groups. Let them run `limit-pair`.
- **Filling the table with every pair first.** It then holds pairs that come after c. Let them run `spread-out`, where the answer should be 0.
- **Noting only that a sum was seen.** Two pairs with one sum make two groups. Let them run `example-2`.
- **Sorting the list first.** The order of positions is part of the rule. Let them run `falling-run`.

## Prerequisites

- Nested loops where each one starts after the one outside it.
- A hash map that keeps a count for each key.
