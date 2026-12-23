## Pattern

Binary search on a count, not on a value: how many of the first `k` values come from the shorter array.

## Key insight

The first `k` values are the front of one array plus the front of the other. Choosing how many `a` gives fixes how many `b` gives. Then one comparison, the next value in `a` against the last taken from `b`, rules out every choice on one side.

## Questions that lead there

1. Show `question`. Where can the smallest value of all be? And the next one?
2. Show `walk`, then step through it. How many steps does it take to reach the kth value?
3. Stay on the last step. Where do the blue values sit in each array? Did the order they came in matter?
4. If `a` gives `i` of the `k` values, how many must `b` give?
5. Show `search` at its start. What is each row of the table?
6. `b` has six values and `k` is 7. Which row can't work? Take the first step.
7. Step to the first try. The next value in `a` is not smaller than the last from `b`. Could taking more from `a` help?
8. Step to the second try. A smaller value was left behind in `a`. Could taking fewer from `a` fix that? Step through the rest.
9. Why does the row stay when `a` gives enough, but go when it gives too few?
10. Why search the shorter array?

## Traps

- **Throwing away the wrong front.** Ask: "Two values differ. Which one's front is safe to drop?" Let them run `swapped-halving-trap`.
- **Starting the search at 0 every time.** Ask how many the longer array would have to give if the shorter one gave none. Does it have that many? Let them run `last-of-everything`.
- **Dropping a row that is enough.** Ask whether the row they just tried could be the answer. Let them run `example-4`.
- **One array gives nothing.** Ask what the last value taken from an array is when none were taken. Let them run `all-of-a-first`.

## Prerequisites

- Merging two sorted arrays.
- Binary search, including how its two bounds move.
