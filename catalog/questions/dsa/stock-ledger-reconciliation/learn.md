## Pattern

One running total for each name in a hash map, then a walk through the names in sorted order.

## Key insight

A record changes only the stock it names. Add starting counts and changes, take final counts away, and each stock's total ends as its difference.

## Questions that lead there

1. Show `question`. How would you work out the difference for one stock, by hand?
2. If you do that for every stock, how many times do you read each list?
3. When you read one record, how many stocks does it change?
4. So what would you have to remember to read each list only once?
5. What should a stock's total be before its first record? Which case does that settle?
6. Show `running-totals`, then step through it. What does a final count do to the total, and why?
7. On the last step, read along one row of the grid. What does it add up to?
8. What does a total of zero tell you? What does one below zero tell you?
9. The map's names are in the order they first appeared. What has to happen before the report? Show `report-in-order`, then step through it.
10. What if you only checked the stocks on the start list? Show `skipped-stock`, then step through it.

## Traps

- **Skipping stocks that are only in the final list.** Ask: "The final list expects some, and we never had any. Is that a match?" Let them run `final-only-stock`.
- **Skipping stocks that are only in the transactions.** Ask: "Where does this stock's total start, if the start list leaves it out?" Let them run `transaction-only-stock`.
- **Keeping only the last change.** A stock can change many times. Let them run `repeated-changes`.
- **Subtracting the wrong way round.** Ask: "We have fewer than expected. Should the difference be above or below zero?" Let them run `single-mismatch`.
- **Reporting in the order names first appear.** Let them run `unsorted-names`.
- **Sorting the finished lines, not the names.** Ask: "Which is smaller, a colon or a digit? So where does s10 go, next to s1?" The large test `random-ledgers` catches it.

## Prerequisites

- Reading and updating a map by key, with a default for a missing key.
- Splitting text at a colon and turning part of it into an integer.
- Sorting text by character code.
