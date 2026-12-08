## Pattern

Totals over rows that pass two tests, where each test compares a row with the other rows in the same table.

## Key insight

A row counts only if the other rows agree with it in the right way. Ask the question about each hive on its own, against all the others, then total only the hives that pass both tests.

## Questions that lead there

1. In the example, which hives share a 2015 value with another hive? Name them.
2. For hive 3, is there any other hive with the same 2015 value? What do you compare to decide that?
3. Which hives share an apiary with another hive? Check both coordinates for each pair.
4. In `one-coordinate-match`, take hives 1 and 2. Which of their coordinates agree? Do they stand at the same apiary?
5. In `site-repeated`, if you drop the site test, which hives come back that should not?
6. What is the total of the hives that pass both tests? What do you return when none pass?
7. For each hive, how many other rows does your query look at? Does that change as the table grows?

## Traps

- **Matching on one coordinate.** Two apiaries on the same latitude get treated as one site. Ask: "In `one-coordinate-match`, hives 1 and 2 have the same latitude. Do they stand at the same place?" Run `one-coordinate-match`.
- **Testing the 2015 value for exactly two.** A value shared by three hives is missed. Ask: "How many hives share the 2015 value 40 in your dataset?" Run `value-shared-three`.
- **Ignoring a repeated site.** Two hives on one apiary both get counted. Ask: "Hive 11 and hive 12 stand at the same place. Should either of them count?" Run `site-repeated`.
- **Forgetting the empty total.** The total comes back as nothing instead of zero. Ask: "What does your query return when no hive passes?" Run `nothing-qualifies`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Matching a row against other rows in the same table.
- Summing a column and rounding the result.
