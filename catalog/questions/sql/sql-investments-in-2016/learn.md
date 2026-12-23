## Pattern

Keep a row because of what the other rows of its own table say. For each row, search the same table once for a match that must be there and once for a match that must not be there. Then total the rows that are left.

## Key insight

Each test is a yes or no question that one hive asks of all the other hives. The search must leave out the hive's own row, compare both coordinates in one go, and read the whole table. A hive that does not count can still be the match another hive needs.

## Questions that lead there

1. Look at Ada's row. Which other hives do you need to look at to say whether it counts? (picture: six-hives)
2. For the first test, which rows have the same 2015 value as Ada's hive? And as Finn's? (picture: value-test)
3. Finn's search finds one row. Whose row is it, and should it be allowed to help Finn? (picture: value-test)
4. Which condition makes a hive skip its own row, and why is the keeper's name not safe for that? (picture: value-test)
5. Ada's and Bob's hives have the same latitude. Do they stand on the same site? What must be equal for that? (picture: site-test)
6. The second test passes when the search finds nothing. How is that different from the first test? (picture: site-test)
7. Which hives pass both tests, and which test does each of the others fail? What is the total? (picture: total)
8. Suppose you remove the hives on shared sites first, and only then look for equal values. What happens to Eve's hive, and is that right? (picture: site-first)
9. In a table where no hive passes, what does a sum over no rows give, and what should the answer be? (picture: no-hive)
10. Could you count each value and each site just once? Which counts would you keep in each list, and why are they not the same? (picture: count-groups)
11. Why does keeping only the values with a count of exactly two go wrong? (picture: exactly-two)

## Traps

- **Matching on one coordinate.** Two sites on the same latitude are taken for one. Ask: "Eli's and Fay's hives have the same latitude. Do they stand at the same place?" Run `one-coordinate-match`.
- **Letting a hive match itself.** The search for an equal 2015 value finds the hive's own row, so every hive passes. Ask: "There is one hive in the table. Which other hive has its value?" Run `single-row`.
- **Asking for exactly two equal values.** A value that three hives share is missed. Ask: "How many hives have the value 40 here, and should they count?" Run `value-shared-three`.
- **Running one test on what the other left.** The hives on shared sites are removed first, so a hive can lose its only match. Ask: "Dov's hive does not count. Is it still another hive with Eve's value?" Run `twin-at-shared-site`.
- **Leaving the empty total as it is.** The answer comes back as NULL, not 0. Ask: "What does your query return when no hive passes?" Run `nothing-qualifies`.

## Prerequisites

- Filtering rows with a condition, and joining two conditions with AND.
- Reading the same table twice under two short names.
- A query inside another query's condition.
- Adding up a column and rounding the result.
- NULL: what a sum over no rows gives, and how to put a default in its place.
