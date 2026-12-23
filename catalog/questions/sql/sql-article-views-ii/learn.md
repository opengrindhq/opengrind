## Pattern

Grouping by two columns at once, then keeping the groups that hold two or more different values of a third column.

## Key insight

One group is one visitor on one day. Inside it, count the different stops, not the plays. A visitor belongs in the answer when at least one of their days has two or more, and is listed once however many days pass.

## Questions that lead there

1. Four visitors and ten plays: which visitors played two different stops on one day? Fill in each visitor's two days by hand. (picture: meet)
2. Put all of visitor 23's plays in one group. How many different stops does it hold, and does that mean visitor 23 belongs in the answer? (picture: which-group)
3. What did that group lose, and what would you add so that each group is one cell of the table you filled by hand? (picture: which-group)
4. Look at visitor 22's group. How many plays are in it, and how many different stops? (picture: which-count)
5. Which of those two numbers does the question ask about, and how do you get it? (picture: which-count)
6. Each group now has its count. Which groups stay, and why can that test only run after the grouping? (picture: once-each)
7. Visitor 21 is there twice now. What does each of the two rows stand for? (picture: once-each)
8. How do you turn those rows into one row for each visitor, lowest number first? (picture: once-each)
9. Could you find the same visitors with no counting, by matching each play to another play? What must be the same in the two plays, and what must differ? (picture: pairs)

## Traps

- **Grouping by visitor alone.** All of a visitor's days fall into one group, so stops from different days are counted together. Ask: "Visitor 5 played A1 one day and B2 the next. Did they play two stops on one day?" Let them run `cross-day-mix`.
- **Counting plays, not stops.** The rows of each group are counted, so a stop played three times counts as three. Ask: "Visitor 1 played the same stop three times on one day. How many different stops is that?" Let them run `repeat-same-stop`.
- **One row for each day that passes.** The days with two or more different stops are listed as they are, so a visitor with several of them is repeated. Ask: "Visitor 7 played two different stops on each of three days. How many rows should they get?" Let them run `many-qualifying-days`.

## Prerequisites

- Grouping rows by more than one column.
- Counting the different values in a group.
- Testing a group after it is counted, and how that differs from testing a row.
- Reading from a query placed inside another query.
- Removing repeated rows and sorting a result.
