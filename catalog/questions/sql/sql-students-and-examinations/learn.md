## Pattern

Counting matches for every pair of two lists, when some pairs have no match and must still show 0. The running example is a small music school. Ana sat the flute twice on one day, Ben sat it once, Cleo never sat a test, and nobody sat the harp.

## Key insight

Pairs come first, sittings second. A group exists only when some row falls into it, so the sittings can't list a pair nobody sat. The two lists can: every pupil beside every instrument. Attach the sittings to those pairs and keep the pairs that match nothing. Then count the sittings, not the rows, so an empty pair gives 0.

## Questions that lead there

1. Look at the three tables (picture: school). How many rows should the answer have, and which of them have no sitting behind them?
2. Suppose we join the sittings to their names and count by pupil and instrument (picture: lost-pairs). Which pairs come out, and why are the others missing?
3. Which tables know about Cleo and the harp (picture: every-pair)? How could you get every pupil beside every instrument from them?
4. When does a sitting belong to a pair (picture: attach)? What should happen to a pair that no sitting matches?
5. What goes wrong if only the pupil has to match (picture: half-match)? Which rows are false?
6. A pair with no sitting still has one joined row (picture: what-to-count). What should we count so that it gives 0?
7. Ana has two sittings on one day (picture: one-day). What would counting the dates say?
8. Two pupils are both called Kim (picture: same-name). What should decide which rows form a group?

## Traps

- **Starting from the sittings.** They join the sittings to the names and count, so a pupil with no sitting has no row. Ask: "Which rows does your query give a pupil who never sat a test?" Run `nobody-took`.
- **Matching the pupil only.** They attach the sittings by pupil and forget the instrument. Ask: "What count does Ana get on the harp?" Run `mixed-school`.
- **Counting rows.** They count every joined row, so an empty pair shows 1. Ask: "How many joined rows does Cleo have on the harp, and is that row a sitting?" Run `mixed-school`.
- **Counting days.** They count the different dates, so two sittings on one day count once. Ask: "Oda sat the oboe twice on one day. How many sittings is that?" Run `same-day-attempts`.
- **Grouping by name.** They group by the pupil's name, so two pupils become one. Ask: "What does your query do with two pupils called Kim?" Run `shared-name`.

## Prerequisites

- Counting rows with COUNT and GROUP BY.
- Joining two tables on more than one column.
- Knowing that a join can keep unmatched rows, with NULL in the other table's columns.
- Knowing that COUNT of a column skips NULL.
