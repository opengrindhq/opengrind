## Pattern

Binary search on the answer: name a limit, count the pairs it allows with one greedy walk over the sorted values, and rule out every limit on one side of it.

## Key insight

If `p` pairs fit under one limit, the same pairs fit every bigger limit. So the limits split once, into those that are too small and those that work, and one check in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Pick 2 pairs yourself. What is your widest gap?
2. For one pair, which two values would you pick? Does their position in the list matter?
3. Once the values are sorted, why is it enough to pair neighbours?
4. A new value comes in. What two things can it do? Show `fill`, then step through it.
5. How many boxes is that for 100,000 values and 50,000 pairs?
6. Suppose I name a limit, such as 3. How would you count the pairs that fit under it?
7. Should you pair the first two values that fit, or wait? Show `count-pairs`, then step through it.
8. At limit 1, both 1 with 2 and 2 with 3 fit. Why does the walk count only one of them?
9. Limit 1 is too small. Which other limits do you now know about? What if limit 3 works?
10. What is the smallest limit worth checking, and the largest?
11. Which limit should you check first? Show `halve-limits`, then step through it.
12. When a limit works, why does `high` move onto it and not past it?

## Traps

- **Walking the list unsorted.** Ask: "Which value is closest to 10, and where does it stand in the list?" Let them run `unsorted-chain`.
- **Looking only at the smallest values.** Ask: "Must the one pair come from the smallest values?" Let them run `far-first-trap`.
- **Using one value twice.** Ask: "Can a value sit in two pairs at once?" Let them run `overlap-trap`.
- **Moving high past the limit that works.** Ask: "If this limit works, could it be the answer?" Let them run `example-1`, where that returns 0.

## Prerequisites

- Sorting a list and walking through it once.
- Binary search on a sorted list.
- Saying why a greedy choice is safe, at least informally.
