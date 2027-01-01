## Pattern

Prefix sums, with the nearest 1 on each side: store them once, then answer any range with a few reads.

## Key insight

The zeroes that count are exactly those between the first 1 and the last 1 in the range. Their number is the length of that stretch minus the 1s in it, and both come from lists stored once.

## Questions that lead there

1. Show `question`. In the query from 0 to 8, which zeroes count? What is wrong with the others?
2. How would you answer one query by walking its range? What do you do with a zero when you can't tell yet? Show `every-scan`, then step through the first line.
3. Step through the other two lines. What is being read again?
4. How many reads is that for 100,000 long queries on 100,000 positions?
5. Look at the green zeroes. Which two 1s decide where they begin and end?
6. How could you know the first 1 after any position without searching for it? Show `build-next`, then step through it.
7. What does the mirror of that walk give you? Show `outer-ones`, then step through it.
8. What does it mean when the next 1 after `l` is past `r`?
9. You know where the stretch starts and ends. What must you take away from its length to leave only zeroes?
10. How do you count the 1s in any stretch with two reads? Show `build-ones`, then step through it.
11. Which two entries does a query read? Show `subtract`, then step through it.

## Traps

- **Counting zeroes up to the end of the range.** Ask: "Does a zero after the last 1 have a 1 on its right?" Let them run `trailing-zeros-trap`.
- **No check for a range without a 1.** Ask: "What do the two reads give when there is no 1 to find?" Let them run `zeros-only`.
- **Reading the count at the last 1, not after it.** Ask: "Does that entry include the last 1 itself?" Let them run `alternating`.
- **Using 1s outside the range.** Ask: "Can the 1 at position 0 help a query that starts at 1?" Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them, in either direction.
- Ranges with both ends included, and their length.
