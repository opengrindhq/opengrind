## Pattern

Dynamic programming over prefixes: one best total for each number of values, built from pieces that grow to the right.

## Key insight

Fix the last piece, and what comes before it is the same question on a shorter list. A growing piece's score needs only its three smallest values, because a value pushed out never comes back.

## Questions that lead there

1. Show `question`. What does the piece `[4, 1, 7]` score? What does the whole row score as one piece?
2. Some piece comes last. If you knew where it starts, what else would you need to know?
3. How would you find that, with no cleverness at all? Show `every-split`, then step through it.
4. Which questions came up more than once? How many different questions are there in all?
5. So what would you store, and what goes in the box for zero values?
6. A piece grows by one value. Which of its values can still matter for the third smallest?
7. Show `fill-boxes`, then step through it. Why is a box final before any piece starts from it?
8. What should happen at a start whose box is still -1?
9. How much work is that for 1,000 values?

## Traps

- **Starting from a box that is still -1.** Ask: "How were the values before this piece split?" Let them run `example-3`, where it returns 7 instead of 3.
- **Leaving values over at the end.** Taking the best of all the boxes forgets that every value must be in a piece. Let them run `only-triples-trap`, where it returns 5 instead of 4.
- **Taking the third value as it stands in the row.** The third smallest depends on size, not place. Let them run `small-shuffle`, where it returns 2 instead of 3.
- **Using only pieces of exactly three.** Ask what happens with four values. Let them run `only-triples-trap`, where it returns -1.
- **Returning 0 when no split exists.** Let them run `example-2`.

## Prerequisites

- Arrays and nested loops.
- Keeping the smallest few values while reading a list.
- Recursion, enough to read a tree of calls.
