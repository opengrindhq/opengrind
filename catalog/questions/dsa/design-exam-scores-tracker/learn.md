## Pattern

Prefix sums over a list that arrives already sorted, with a binary search for each end of the range.

## Key insight

Times only grow, so the records in any time range are one block of neighbours. That block's total is one stored total minus another.

## Questions that lead there

1. Show `question`. Which records count for the second query? What do you do with their scores?
2. How would you answer a query with no cleverness at all? Show `read-all`, then step through it.
3. The last query returned 0. How many records did it read?
4. Look at the green records in each step. Can a record between two green ones be left out? Why not?
5. So the answer is always one block. If you knew where it starts and stops, what would you still have to work out?
6. What could you write down as each record arrives, so that no score is ever added twice? Show `running-totals`, then step through it.
7. Which two of those totals give you one block? Show `subtract`, then step through it.
8. In the last step, both ends are the same place. What does that say about the range?
9. The times are sorted. You look at one in the middle and it is too early. What do you know about the ones before it? Show `find-ends`, then step through it.
10. What does the second search look for, and why isn't it the end time itself? Show `end-left-out`.

## Traps

- **Stopping at the end time.** The range counts both ends. Ask: "A record is stamped exactly at the end. Which side of the cut should it be on?" Let them run `inclusive-end`, which gives 0, not 10.
- **Starting after the start time.** A record at exactly the start counts too. Let them run `inclusive-start`.
- **No zero before the first record.** Then a range that begins at the first record has no total to take away. Let them run `inclusive-start` with the totals stored without it.
- **Looking up the start and end as if records sat there.** A range may begin and end between records. Let them run `interleaved`.
- **Counting the record the end search lands on.** It can be past the range. Let them run `gap-between`, where nothing is in range.

## Prerequisites

- Binary search on a sorted list, for the first item that is at least a value.
- Running totals of a list.
