## Pattern

Counting how often two names appear together, then keeping the pairs that reach a set number: group by both columns, count the rows, and filter the groups by their count.

## Key insight

One row of the answer is a pair, not a person. So both names decide which group a row goes into. A soloist can have three pieces in all without having three with any one conductor. The test on the count comes after the grouping, because a single row has no count to test.

## Questions that lead there

1. Look at the log. How many pieces did Nia perform, and how many did Tom? (picture: meet)
2. Only Nia is in the answer. What is different about Tom's pieces? (picture: meet)
3. Suppose we make one group for each soloist. What count does Tom get, and does Tom pass? (picture: one-name)
4. That query must show one conductor next to Tom. Which one should it be? (picture: one-name)
5. What does one row of the answer stand for, and so which columns should decide the group? (picture: two-names)
6. How many groups do Tom's rows make now, and what does each one count? (picture: two-names)
7. Which pairs should go, and why can't a test on single rows remove them? (picture: cut)
8. Nia and Eve have exactly three. What happens to them if the test says more than three? (picture: off-by-a-piece)
9. Who gets in if the test says two or more? (picture: off-by-a-piece)
10. Nothing so far promises an order. What would you add, and which column decides when two rows have the same soloist?

## Traps

- **Counting by soloist alone.** The query adds up a soloist's pieces under every conductor. Ask: "If Ivo worked with three conductors, how many pairs is that?" Let them run `soloist-many-conductors`, then `same-total`, where a soloist with no qualifying pair gets in.
- **Testing for more than three.** The query reads "at least three" as "more than three". Ask: "Is a pair with exactly three pieces in the answer?" Let them run `exactly-three`.
- **Letting two pieces through.** The test starts at two. Ask: "What should happen to a pair with two pieces?" Let them run `two-pieces`.

## Prerequisites

- Grouping rows by a column, and what one output row for each group means.
- Counting the rows in each group.
- Filtering single rows with WHERE.
- Sorting a result by two columns.
