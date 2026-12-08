## Pattern

A total that builds up one evening at a time, kept separately for each guest.

## Key insight

Each guest's total is a sequence of their own evenings in date order. Add up their games from the first evening through the current one, the current one included. Other guests' rows and the order the rows were stored in must not change the total.

## Questions that lead there

1. Take Ana in the example. Which of her evenings count toward her total on 3 February?
2. Does Ben's game on 3 February belong in Ana's total? Why not?
3. Ana's rows are typed in date order in the example. Could the table store them in another order? Would a stored row number always give you the right order?
4. What should Cal's total be on his only evening, and which rows did you add up to get it?
5. If you add up the rows for each date, what must change so that each guest keeps a separate total?
6. Once each guest's evenings sit in date order, how would you add up the games so far on each row?
7. Which rows does Ana's total on 7 February include, and how many games is that?

## Traps

- **Mixing the guests together.** They add the games of every row by date, so Ben's games reach Ana's total. Ask: "Whose games are in Ben's total on 3 February?" Let them run `interleaved-guests`.
- **Ordering by the stored row number.** They sort by the order the rows were typed in. Ask: "Were all the rows typed in date order?" Let them run `out-of-order-insert`.
- **Leaving out the current evening.** They add only the evenings before the row. Ask: "What is Cal's total on his only evening?" Let them run `single-visit`.

## Prerequisites

- Adding up numbers within groups.
- Sorting rows by a date stored as text.
- Reading a table with one row per guest per day.
