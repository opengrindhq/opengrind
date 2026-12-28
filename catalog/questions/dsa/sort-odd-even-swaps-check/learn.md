## Pattern

Find what a move can never change, then check only that. Here it is the order of the even values and the order of the odd values.

## Key insight

A swap always trades one even and one odd value. So two values of the same kind never pass each other, and each kind must already climb from left to right.

## Questions that lead there

1. Show `question`. Which neighbours may swap here, and which may not?
2. How would you sort it with only these swaps? Show `real-swaps`, then step through it.
3. In that picture, compare the row at the start with the last row. What happened to the order of the blue values? And the orange ones?
4. Show `stuck`, then step through it. Why can 3 never get past 9, even if other values move away?
5. So what must be true of the even values before any swap is made? And of the odd ones?
6. How could a sorted copy help you check that? Show `two-orders`, then step through it.
7. If both kinds are in order but the array is not sorted, which two neighbours can you always swap?
8. Do you need the sorted copy at all? What is the least you must remember while reading once? Show `two-lanes`, then step through it.
9. What if a value equals the last one of its kind?

## Traps

- **Comparing only neighbours.** An even value between two odd ones hides them from each other. Show the neighbours-miss picture, and let them run `neighbour-trap`: the answer is 0, and this check gives 1.
- **Checking only the even values.** Let them run `example-2`. Its one even value is fine, but 3 and 1 are both odd and out of order.
- **Asking if the whole array is already in order.** That ignores the swaps. Let them run `example-1`, where three swaps sort it.
- **Treating equal values as out of order.** Two equal values never need to pass each other. Let them run `pairs-of-duplicates`.

## Prerequisites

- Arrays and a single pass over them.
- Telling even from odd with the remainder after dividing by 2.
