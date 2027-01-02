## Pattern

A filter in one pass: test each row on its own, and copy the ones that pass to a new list.

## Key insight

Whether a row stays depends only on its own chosen cell. So one look at each row, from top to bottom, settles everything and keeps the order.

## Questions that lead there

1. Show `question`. Which cell of each row matters here, and what must it be?
2. Suppose you edit the list itself. What happens to the later rows when you delete one? Show `delete`, then step through it.
3. After a deletion, which row is at the place you just tested? Have you tested it yet?
4. If all 100,000 rows fail, roughly how many moves is that?
5. To decide about one row, do you need to know anything about the other rows?
6. So what could you do in place of deleting? Show `one-walk`, then step through it.
7. Why does the result come out in the original order?
8. Now the operator is GT, the value is 12 and a cell holds 9. Does that row stay? Show `text-order`, then step through it.
9. What decides when one text is the start of the other, as with 12 and 120?

## Traps

- **Skipping a row after a deletion.** Stepping forward misses the row that moved into the gap. Let them run `no-match`.
- **Comparing as numbers.** Ask: "Every cell is a string. What does that say about 9 and 20?" Let them run `text-not-number`.
- **Keeping an equal cell for LT or GT.** Ask whether a text comes before itself. Let them run `lt-boundary` and `gt-boundary`.
- **Checking only the start for INCLUDES.** Ask where "an" appears in "banana". Let them run `contains-middle`.
- **Treating an empty value as no match.** An empty value appears in every cell. Let them run `contains-empty`.

## Prerequisites

- Reading a list of rows, and picking a cell by its place in the row.
- Comparing two strings in your language.
