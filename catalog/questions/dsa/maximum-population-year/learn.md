## Pattern

Count how many intervals cover each point, by tracking only the places where the count changes.

## Key insight

The population only changes in the years when someone is born or dies. Record a change at those years, then walk the years in order with a running total. You never need to recount the whole crowd for each year.

## Questions that lead there

1. For one year, which people are counted? Who is left out?
2. How many years are there, and how many people? Would counting each year be fast enough here?
3. In which years does the population change?
4. What happens to the running total at a birth? At a death?
5. When two years tie for the top, which one does the problem want?

## Traps

- **The death year.** Ask: "Is a person counted in the year they die?" Let them run `death-year-trap`.
- **Ties.** Ask which year to keep when the population ties. Let them run `tie-across-decades`.

## Prerequisites

- Looping over a range of years.
- Keeping a running total across a list.
