## Pattern

Picking one item from each of several lists so that a rule holds across every pair of picks.

## Key insight

Each choice of one name per list is a candidate, and it is valid only when all three pairs of names differ. Every pair needs its own test. Names are compared exactly as stored, and entry numbers play no part.

## Questions that lead there

1. In the example, how many choices of one north, one south and one reserve name exist before any filtering?
2. Take north Bea and south Bea. Can that pair sit in a valid choice, whatever the reserve name is?
3. Take north Ada, south Dan and reserve Ada. Which pair clashes, and would a filter that checks only north against south catch it?
4. Does the entry number in one table decide which names it pairs with in another, or can any north entry pair with any south entry?
5. If a name is listed twice in the north table, how many valid choices come back with it? What does the statement say about repeated entries?
6. How would you write one test for each of the three pairs, and what must be true for a choice to come back?

## Traps

- **Checking only some pairs.** They compare two pairs and skip the third, often the north and reserve names. Ask: "Pick a north name and a reserve name that are the same. Does your filter stop that choice?" Run `first-third-clash`.
- **Tidying names before comparing.** They fold case or cut trailing spaces, so Ada and ada look like one name. Ask: "Are Ada and ada the same delegate in this council, or two different stored names?" Run `case-and-space`.
- **Matching entry numbers.** They join the tables on entry_id, so only some combinations survive. Ask: "Does the number on a north entry tell you anything about a south entry?" Run `all-distinct`.
- **Dropping repeated names.** They remove duplicate rows, so a name listed twice gives one row. Ask: "If two north entries both read Kit, how many valid choices does each pairing give?" Run `repeated-name`.

## Prerequisites

- Joining tables that share no key column.
- Comparing text values with not-equal.
- Combining several conditions with AND.
- Sorting a result by several columns with ORDER BY.
