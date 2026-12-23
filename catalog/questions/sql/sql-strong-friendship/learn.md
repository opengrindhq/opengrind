## Pattern

Finding linked pairs that have enough neighbours in common, when each link may be stored in either order: a list with both orders, one row for each pair, a self-join on the shared neighbour, and a test on the count.

## Key insight

A pupil's friends can sit in either column, so first build one list that holds every friendship in both orders, without repeats. Take the pairs from that list, smaller id first, so each pair is there once and is always a pair of friends. Then a shared friend is simply an id on both pupils' lists.

## Questions that lead there

1. Which rows of the table say the same thing twice, and how many friendships are there? (picture: ties)
2. Reading by hand, who are the friends of pupil 1 and of pupil 2, and how many do they share? (picture: ties)
3. You look for pupil 1 in `pupil_a` only. Which friend do you miss, and where is that friend? (picture: friend-list)
4. How would you get every friend of every pupil in one list, with no repeats? (picture: friend-list)
5. The list has two rows for each friendship. How do you keep one row for each pair, with the smaller id first? (picture: pairs)
6. You have the friends of pupil 1 and the friends of pupil 2. What must be equal for a friend to be shared? (picture: shared)
7. Why do pupils 1 and 2 not count each other? (picture: shared)
8. Now do it for every pair. What does one group hold, and what do you test? (picture: count)
9. What if each stored row were used as a pair? (picture: twice)
10. Two pupils share three friends but are not friends. Which part of your query leaves them out? (picture: strangers)

## Traps

- **Looking in one column.** Friends are read from `pupil_b` only, so a friend stored first in the row is missed and the count is too small. Ask: "Where can a pupil's own id sit in a row?" Let them run `both-directions`.
- **The same pair twice.** The pairs come straight from the stored rows, so a friendship stored in both orders is returned twice. Ask: "How many rows does one friendship give in your result?" Let them run `both-directions`.
- **Stopping one short.** Only pairs with more than three shared friends are kept. Ask: "What happens to a pair who share exactly three?" Let them run `exactly-three`.
- **Lowering the bar.** Pairs who share two friends are kept. Ask: "What is the smallest count that qualifies?" Let them run `two-in-common`.
- **Forgetting the friendship.** Any two pupils who share enough friends are returned. Ask: "Must the two pupils be friends with each other?" Let them run `not-friends`.

## Prerequisites

- Reading a table of links, one row for each link.
- Stacking the rows of two queries, with or without repeats.
- Joining a table to itself under two names.
- Grouping rows, and testing a group's count.
