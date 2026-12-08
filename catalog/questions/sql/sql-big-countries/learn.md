## Pattern

Picking rows that pass at least one of two tests, where a row counts when either measure reaches its threshold.

## Key insight

Either test is enough. A row is kept when the first test holds, or the second holds, or both. A value exactly on a threshold counts as reaching it. Most wrong answers miss either the boundary value or the case of one measure alone.

## Questions that lead there

1. In the example, which countries are big by land? Which are big by population? Which are big by both?
2. What about Dunmoor? Is it big by either measure, and how close is it to each threshold?
3. If a country has a land area of exactly 500000, does the statement count it as big? Which word tells you?
4. If you keep only the countries that pass the land test, which example countries do you lose?
5. Suppose you require both tests. What happens to Brisko, which passes only the population test?
6. What should the result be when no country passes either test? Does your query still return the right answer?
7. Read your condition out loud. Does a row get kept when only one of its two tests is true?

## Traps

- **Using a strict comparison.** The candidate writes greater-than and drops a country sitting exactly on a threshold. Ask: "Does a country with exactly 40000000 people count as big?" Let them run `threshold-edge`.
- **Requiring both measures.** The candidate joins the two tests so that both must pass. Ask: "Is a country big by population alone still big?" Let them run `one-measure-only`.
- **Adding a default row.** The candidate fills the result with a placeholder when nothing qualifies. Ask: "What should come back when no country reaches either threshold?" Let them run `nothing-qualifies`.
- **Ignoring an empty atlas.** Ask: "What does your query return if the table has no rows at all?" Let them run `empty-table`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Combining two conditions with AND and OR.
- Reading a threshold as a boundary that is included or excluded.
