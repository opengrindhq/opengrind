## Pattern

Totals, rates and a best-choice for each car, built from stays that have a start, an end and a fee.

## Key insight

Measure each stay in minutes and keep the fractions of an hour. Choose the busiest lot from the minutes added up per car and per lot, never from the latest stay.

## Questions that lead there

1. In the example, how many minutes did car GH-118 spend in Quay, and how many in Mill?
2. Would a stay of 20 minutes be worth a whole hour, part of an hour, or nothing, in your rate?
3. For GH-118, which lot has more total minutes? Is that also the lot of its most recent stay?
4. If two lots of one car had exactly the same minutes, which name would you return, and why?
5. How many rows does one car leave in the answer, however many stays and lots it has?
6. Before you pick a lot, what must you add up for each car and each lot?
7. In what order should the cars appear in the answer?

## Traps

- **Counting whole hours.** They cut each stay to whole hours before adding, so short stays lose their time. Ask: 'How many hours is a 20 minute stay?' Let them run `partial-hours`.
- **Taking the latest lot.** They pick the lot of the last stay, which is not always the busiest. Ask: 'Is the lot of the last stay the one with the most minutes?' Let them run `several-lots`.
- **Breaking ties by the last name.** They pick the lot that sorts last when two lots tie. Ask: 'When two lots tie, which one does the statement name?' Let them run `lot-tie`.

## Prerequisites

- Subtracting two date and time values stored as text.
- Adding up rows with GROUP BY.
- Integer division, where 7 divided by 2 gives 3.
- Sorting text values, where 'Ash' comes before 'Brook'.
