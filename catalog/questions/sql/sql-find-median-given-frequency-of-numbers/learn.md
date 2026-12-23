## Pattern

Finding a middle value when each value comes with a count, without writing the full list out.

## Key insight

The middle is a position among riders, not among rows. Add up the riders in fare order, and each count is the last position its fare holds. The first fare whose count reaches a middle position is the fare that rider paid.

## Questions that lead there

1. Look at the ferry_tallies rows. If every rider stood in line, lowest fare first, how many places would each fare take? (picture: tally-rows)
2. The middle row says 120. Which riders stand in the middle of the line, and what did they pay? (picture: middle-row)
3. Ten riders share two middle positions. Which two sums on the total give both, and what do the same sums give for seven riders? (picture: middle-positions)
4. Add up the riders from the lowest fare. What does the count after each fare tell you about its place in the line? (picture: rider-blocks)
5. You want position 6. Which is the first fare to reach it, and why not a dearer fare that reaches it too? (picture: first-to-reach)
6. You have both middle fares. What is lost if you keep only the lower one, or divide by a whole 2? (picture: average-two)
7. The rows are not stored in fare order. What goes wrong if you add the riders in the order they are stored? (picture: adding-order)
8. Every fare has 0 riders. What is the total, and how many rows does your query return? (picture: nobody-rode)

## Traps

- **Taking the middle row.** The candidate sorts the rows and takes the middle one, so each fare counts once. Ask: "The cheapest fare has five riders and two dearer fares have one each. Which fare did the middle rider pay?" Let them run `frequency-skew`.
- **Dropping the second middle.** With an even total, the candidate returns only the lower middle fare. Ask: "Four riders pay 10, 10, 30 and 30. What is the median?" Let them run `even-adjacent`.
- **Adding in stored order.** The candidate adds up the riders by tally_id. Ask: "Your count for a fare should be the riders who paid that fare or less. Is it?" Let them run `unsorted-rows`.
- **Losing the half.** The candidate divides the two fares by a whole 2, which drops the half before the rounding. Ask: "The middle fares are 15 and 20. What does your division give?" Let them run `half-fare`.
- **Returning a NULL row.** The candidate never checks the total, so a table with no riders gives one row holding NULL. Ask: "Nobody rode. How many rows come back?" Let them run `no-riders`.

## Prerequisites

- Sorting rows with ORDER BY, and filtering them with WHERE.
- Adding up a column with SUM, and what SUM gives over no rows.
- What a window function is, at least in outline.
- Whole-number division, and rounding with ROUND.
