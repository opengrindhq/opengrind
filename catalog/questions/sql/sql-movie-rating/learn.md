## Pattern

Two separate winners, each picked by a count or an average, returned together in one column.

## Key insight

Each answer is its own question, with its own rows and its own date rule. Solve each one as a single row, then put the two rows one under the other.

## Questions that lead there

1. Count the scores each member gave, using every date. Which member comes out on top in the example?
2. Does the film average use the same scores as the count? Which scores does it use?
3. In the example, which films have a February score at all? Which one has the best February average?
4. If two films had the same February average, which one should come back? How does your query decide that?
5. If two members had the same count, how would your query choose between them?
6. How many rows does the answer have, and which part of the query produces each one?
7. Once the two single rows are stacked, could two different answers ever merge into one?

## Traps

- **Using the same dates for both parts.** The member count can drift when a date filter reaches it. Ask whether a March score should change who has the most scores. Run `outside-february`.
- **Ignoring the tie on the film average.** Two films can share a February average. Ask which title should come back when the averages are equal. Run `tied-films`.
- **Ignoring the tie on the count.** Two members can give the same number of scores. Ask how the query decides between them. Run `tied-raters`.
- **Forgetting the empty February.** A table can have scores but none in February. Ask what the film part returns then. Run `no-february`.

## Prerequisites

- Counting rows per group with GROUP BY.
- Filtering a text date by its month.
- Sorting on a second key to break ties.
- Putting two results together in one column.
