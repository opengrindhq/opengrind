## Pattern

Comparing each group with a figure that depends on its own time period, such as its company average for that month.

## Key insight

The company average for a month is one number that every crew in that month is measured against. Work it out once from all the slips in that month, not from the crews' own averages. Then compare each crew with it.

## Questions that lead there

1. On the example, what is the company average for 2026-03? Which slips did you add up?
2. How many slips does the deck crew have in March, and how many does the galley crew have?
3. Here both crews have two slips, so averaging the two crew averages also gives 2100 for March. What if one crew had one slip and the other had four? Would the two figures still agree?
4. In April, is the deck crew's average above or below the company average? Work it out from the four slips.
5. Where does the company average come from in your query? Is it the same number on every row of its month?
6. What should the verdict be when a crew's average equals the company average exactly? Which branch of your query catches that case?
7. A crew has no slips in some month. Should it get a row for that month at all?

## Traps

- **Averaging the crew averages.** The company figure is built from the crews instead of the slips. Ask: does a crew with one slip count as much as a crew with four? Let them run `uneven-headcount`.
- **Leaving out the tie.** A crew that matches the company average is not above or below. Ask: what does your CASE say when the two averages are equal? Let them run `equal-averages`.
- **Inventing rows for absent crews.** A crew paid only in some months should not appear in the others. Ask: should the engine crew have a row for January? Let them run `partial-presence`.

## Prerequisites

- Averages over a group with AVG.
- Grouping rows by two columns at once.
- Comparing two numbers with greater than, less than and equal.
- Joining a result back to the rows it came from.
