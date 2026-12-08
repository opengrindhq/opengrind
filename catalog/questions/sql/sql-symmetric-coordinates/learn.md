## Pattern

Pairing each row with a partner row in the same table, where the partner is found by swapping two values.

## Key insight

A mirror pair is one row matched with another row of the same table. A spot can be its own mirror, and then the rule is different. Count the stakes on each spot first, so every spot appears once and repeats cannot multiply the pairs.

## Questions that lead there

1. Take the first stake in the example. Which other stake is its mirror, and how do you know?
2. Suppose two stakes sat on (4,6) and one on (6,4). If you matched raw stakes, how many rows would that give?
3. Could one pair be listed twice? Write down both orders of the pair (1,2) and (2,1). Which one should appear?
4. A spot like (3,3) is its own mirror. Does one stake there make a pair? What about two stakes?
5. How could you make sure each spot appears only once before you look for its mirror?
6. Once each spot has a count, how would you keep only the pairs where x is less than y, plus the diagonal spots with enough stakes?
7. Does a spot with no mirror stake in the table belong in the answer?

## Traps

- **Matching raw stakes.** Repeated stakes multiply the matches. Ask: "How many rows does a pair give when one side holds two stakes?" Let them run `duplicate-stakes`.
- **Listing a pair twice.** Both orders come back. Ask: "Does the pair (9,1) with (1,9) appear once or twice in your result?" Let them run `one-way-only`.
- **Treating a lone diagonal stake as a pair.** Ask: "Is a stake on (2,2) paired with anything?" Let them run `lone-diagonal-only`.
- **Forgetting a diagonal pair.** Ask: "Where does a spot with two stakes on (3,3) go in your result?" Let them run `double-diagonal`.

## Prerequisites

- Filtering rows with WHERE and comparisons between two columns.
- Counting rows in groups.
- Joining a table to itself on two columns.
- Reading a table where one spot can appear many times.
