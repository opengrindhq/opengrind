## Pattern

Dynamic programming over sizes. Work out how the count for `k` items is built from the counts for `k - 1` and `k - 2`, then go up from the smallest sizes, keeping two counts.

## Key insight

Put item `k` into an arrangement of `k - 1` items: it takes a place, and the item it pushes out moves to the new last place. The result counts in two cases only. Either no item was in its own place before, or exactly one was and item `k` pushed it out. So each of the `k - 1` places gives the count for `k - 1` items plus the count for `k - 2`.

## Questions that lead there

1. Show `question`. Why does the second arrangement not count?
2. How would you count for 4 items with no cleverness at all? Show `every-arrangement`, then step through it.
3. How many arrangements would that check for 12 items? What do the first three columns have in common?
4. Take 2 3 1 and put item 4 into place 1. Where can the item it pushes out go? Show the first step of `put-four-in`.
5. If no item was in its own place before, which places may item 4 take? Show the next step.
6. If exactly one item was in its own place, which place must item 4 take? What if two were? Step to the end.
7. Go back from 4 3 1 2: which arrangement of 3 items did it come from? Could it have come from two?
8. So what is the count for `k` items, from the two counts before it? What are the counts for 1 item and for none?
9. Show `all-calls` and step through it. Which size is worked out twice?
10. Show `two-counts` and step through it. Why can the crossed-out count go?
11. The count is also `n! / e`, rounded. Would you return that? Guess first, then step through `past-the-modulus`.

## Traps

- **Starting with 0 for no items.** Ask: "How many ways are there to arrange nothing?" Let them run `two-items`.
- **Replacing the newer count too early.** Ask: "When the older count is set, does it still get the old value of the newer one?" Let them run `example-1`.
- **Leaving out the remainder.** Ask: "How big is the count for 13 items?" Let them run `wrap-13`.
- **Taking the remainder of a rounded value.** Ask: "How many digits can a floating-point number keep?" Let them run `twenty-items`.

## Prerequisites

- Counting the arrangements of a small set by hand.
- A loop that carries two values from one pass to the next.
- What a remainder is, and that you can take it after each sum or product.
