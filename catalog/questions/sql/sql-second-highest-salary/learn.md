## Pattern

Picking one value by its place in a sorted list, where equal values share a place and the place may be empty.

## Key insight

A place counts an amount, not a person. So keep each different rate once before skipping the top one. Then make sure an empty second place still gives one row: a subquery used as a single value is NULL when it finds nothing.

## Questions that lead there

1. Five deckhands, and Ben and Dan share the top rate. How many places does that rate take, and which rate is second? (picture: meet)
2. Sort the deckhands from the highest rate and skip one row. Who is skipped, and whose rate comes next? (picture: skip-person)
3. The query returned the top rate. Did it skip a person or a place? (picture: skip-person)
4. What could you do to the repeated rates so that one row is one place? (picture: skip-amount)
5. Skip one row of the new list. Who has been skipped now, and which rate is left at the front? (picture: skip-amount)
6. Now everyone is paid the same. How many different rates are there, and what is left after the skip? (picture: nothing-left)
7. The query on its own returns no row at all. What does the question ask for, and what could you put around the query so that there is always a row? (picture: nothing-left)
8. Another way is to number the places. After two deckhands share first place, which number should the next rate get? (picture: numbered)

## Traps

- **Skipping a person instead of a place.** The query sorts the deckhands and skips one row, so a shared top rate comes back as second. Ask: "What does the second row hold when two deckhands share the top rate?" Let them run `tie-at-top`.
- **Returning no row when there is no second place.** The query is right on every table with at least two different rates, but gives an empty result otherwise. Ask: "How many rows come back when there is only one deckhand?" Let them run `one-distinct-rate`.
- **Numbering places with a gap.** `RANK` skips numbers after a tie, so when the top rate is shared, no deckhand is in second place and the result is NULL. Ask: "After two deckhands share first place, which place does the next rate get?" Let them run `shared-top-and-second`.

## Prerequisites

- Sorting rows with `ORDER BY`, and keeping some of them with `LIMIT` and `OFFSET`.
- What `DISTINCT` does to a column with repeated values.
- Putting one query inside another.
- What NULL means, and how it differs from having no row.
