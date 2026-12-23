## Pattern

Keeping the rows that pass at least one of two tests, where a value exactly on a threshold passes.

## Key insight

Each measure gets its own test, and `>=` lets the threshold itself pass. `OR` joins the two tests, so a row stays when the first is true, the second is true, or both are.

## Questions that lead there

1. Which of these five countries are big, and which measure decides it for each? (picture: wanted)
2. Castow has exactly 500,000 square kilometres. What does the test say if you write it with `>`? (picture: thresholds)
3. Which words in the statement tell you whether Castow counts, and which comparison says the same? (picture: thresholds)
4. Tavik is one short on both measures. Does the new comparison let Tavik in? (picture: thresholds)
5. Each country now has two answers. If both must be true, who is left, and who is lost? (picture: one-or-both)
6. How should the two answers be joined so that one is enough? What happens to Wendral, who passes both? (picture: one-or-both)
7. What does `WHERE` do with Tavik's row, and what puts the names in order? (picture: answer)
8. Suppose each test had its own query, and you put one list under the other. Who would be there twice? (picture: two-lists)

## Traps

- **Leaving the threshold out.** A country exactly on a threshold is lost. Ask: "Is a country with exactly 40000000 people big?" Let them run `threshold-edge`.
- **Asking for both measures.** A country that is big by one measure is lost. Ask: "Is a country with a lot of land and few people big?" Let them run `one-measure-only`.
- **Putting two lists together without removing repeats.** A country that is big by both measures comes back twice. Ask: "How many of your lists is Wendral in?" Let them run `every-case`.

## Prerequisites

- Filtering rows with WHERE, which keeps a row only when its test is true.
- Comparing numbers with `>` and `>=`.
- Sorting a result with ORDER BY.
