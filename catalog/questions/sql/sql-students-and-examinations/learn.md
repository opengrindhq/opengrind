## Pattern

Counting matches for every pair of two lists, where some pairs have no match and must still show up with a zero.

## Key insight

Pairs come first, matches second. Make the full list of pairs, then count the matching rows for each pair. A pair that matches nothing still belongs in the list, and its count is zero.

## Questions that lead there

1. In the example, how many rows should the result have, and why?
2. Mara sat the piano twice. What does your count say for her, and why is it 2 and not 1?
3. Imagine a pupil who has never sat anything. Which rows of your result would show that pupil?
4. What happens to a pupil's row if you attach the sittings to the pupils, and that pupil has no sitting?
5. Where could the pairs of pupils and instruments come from, before any sitting is looked at?
6. Once you have every pair, how do you attach each sitting to its pair and count them?
7. For a pair with no sitting, what should the count say, and how do you make the query say it?

## Traps

- **Dropping pupils with no sittings.** They attach the sittings straight to the pupils and lose anyone with none. Ask: What rows does your query keep for a pupil who never sat anything? Run `nobody-took`.
- **Dropping instruments nobody took.** They count from the sittings and miss an instrument with no sittings. Ask: Would a harp that nobody played still appear in your output? Run `unused-instrument`.
- **Counting days, not sittings.** They count distinct dates, so two sittings on one day count once. Ask: If Oda sat the oboe twice on the same day, how many sittings is that? Run `same-day-attempts`.

## Prerequisites

- Counting rows with COUNT and GROUP BY.
- Matching rows across two tables on more than one column.
- The idea that a pair of values can exist before any data is attached to it.
- Knowing that a count over no matching rows is 0.
