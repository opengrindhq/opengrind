## Pattern

Dynamic programming over where the last piece starts, sped up by keeping one best number for even cuts and one for odd cuts.

## Key insight

A piece that starts at an even index has the same signs as the whole array. One that starts at an odd index has the opposite signs. So one running sum prices every piece, and each cut comes down to one number.

## Questions that lead there

1. Show `question`. If you cut before the 6, what sign does it get? What if you don't cut?
2. Some piece has to come last. If you knew where it starts, what else would you need to know to get the total?
3. Show `every-piece`, then step through it. Why is a box final before any piece starts from it?
4. How many pieces is that for 100,000 elements?
5. Show `signs`, then step through it. How does each row compare with the top row?
6. Say you have the running sum along the top row. How would you get the cost of a piece that starts at an even index? At an odd one?
7. Add the best total before the piece. Which part of that sum depends only on where the piece starts?
8. If two even cuts have different numbers for that part, can the smaller one ever win later?
9. Show `head-starts`, then step through it. Which cut gave the answer at the end?

## Traps

- **Taking the sign from the index in the whole array.** Ask what sign the 5 gets when it starts its own piece. Let them run `trap-pair`.
- **Keeping one head start for both kinds of cut.** Ask how an odd cut's number is used at the end of a piece. Let them run `example-1`.
- **Starting the best odd head start at 0.** Ask which odd cut that 0 belongs to. Let them run `lone-negative`.
- **Adding up the absolute values.** The first element always counts with a plus. Let them run `negative-pair`.

## Prerequisites

- Running sums, and the sum of a stretch as the difference of two of them.
- Building an answer for a longer start of the array from shorter ones.
