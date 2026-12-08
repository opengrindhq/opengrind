## Pattern

Filtering rows with a comparison when some values are missing, and the missing rows must still come back.

## Key insight

A comparison with an empty value is neither yes nor no, and a filter keeps only the rows that say yes. So the empty rows vanish unless you name them yourself, as a test of their own.

## Questions that lead there

1. Run your filter on the example table. Which shoppers should be in the result and are not?
2. What is in the referred_by cell of each of those shoppers?
3. For Ada, does the test "referred_by differs from 3" come out yes, no, or something else?
4. What does a filter do with a row whose test comes out as something else?
5. Can any value be equal to an empty cell? How would you ask for the empty cells directly?
6. Put the two tests together. Which shoppers belong in the result, and how many rows is that?
7. A referral from shopper 99 points at no row in the table. Does that change which shoppers you keep?

## Traps

- **Writing only the not-equal test.** They write "referred_by differs from 3" and stop. Ask: "Ada has no referrer. What does the test say for her?" Let them run `nobody-referred`.
- **Testing the empty cell with equals.** They add a test that the cell equals nothing. Ask: "Can any value be equal to nothing?" Let them run `nobody-referred`.
- **Filling the empty cell with a number.** They replace the empty cell with a value and pick 3. Ask: "Which shoppers does that number make look referred by shopper 3?" Let them run `nobody-referred`.
- **Joining to the referrer's row.** They look up the referrer and keep the shopper when no row is found. Ask: "What does the lookup give when the referrer has no row in the table?" Let them run `one-shopper-from-three`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- The idea of a lookup, where one row is matched to another in the same table.
- A test has three possible answers: yes, no, and something else.
- Reading a table where one column can be empty.
