## Pattern

Compare each item with a single target that is the same for every item.

## Key insight

The kids all race against the same richest count. Find that count once, then each kid's answer is one addition and one comparison. Ties count as a yes.

## Questions that lead there

1. If kid 1 gets all the spare candies, which kids is kid 1 compared with?
2. Does that group change when you look at kid 2 instead?
3. What is the one number every kid is compared against?
4. When a kid's total equals that number, should the answer be yes or no?
5. Why does the richest kid's own count belong in the comparison too?

## Traps

- **Ties go false.** Ask what happens when two kids both end up with the most. Let them run `exact-tie`.
- **Only the leader.** Ask whether a kid who is just behind can catch up with the spare candies. Let them run `extra-wins`.

## Prerequisites

- Finding the largest value in a list.
- Writing a comparison that includes equality.
