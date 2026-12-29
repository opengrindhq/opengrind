## Pattern

Counting pairs by their value. Group the sorted list by value, count each group from its multiples, then use running totals to find a position.

## Key insight

Two numbers that are both multiples of `g` have a gcd of `g` or a larger multiple of it. So count the pairs of multiples of `g`, and take away the pairs already counted under `2g`, `3g` and so on. What is left has gcd exactly `g`, and no pair was ever looked at.

## Questions that lead there

1. Show `question`. Which three pairs are there, and what is the gcd of each? What does the query 2 ask for?
2. How would you answer the queries with no cleverness at all? Show `every-pair`, then step through it.
3. How long is that sorted list for 100,000 numbers?
4. Look at the finished list. What do you notice about equal values? What would you need to know about each value to rebuild the list?
5. Three of our numbers are multiples of 3. How many pairs do they make? What can the gcd of such a pair be?
6. One of those pairs is 6 and 6. How do you keep it out of the count for 3?
7. So which value should we count first? Show `exact-counts`, then step through it. Ask for each subtraction before you show it.
8. Add the counts from the smallest value up. If 3 pairs have a gcd of 2 or less, which positions do they fill? Show `running-totals` and step on to check.
9. Which value holds position 3? Is a total of 3 enough? Show `find-position`, then step through it.
10. The totals never go down. How do you find the first one above `q` quickly?

## Traps

- **Stopping at a total equal to the query.** Ask: "A total of 3 covers which positions?" Let them run `group-start` with a search for the first total that is at least the query. It lands too early each time.
- **Dropping repeated numbers.** Ask: "How many pairs do four 9s make?" Let them run `equal-nines` on the distinct values only.
- **Forgetting to take away the larger gcds.** Ask: "Is the gcd of 6 and 6 equal to 3?" Let them run `example-3` without the subtraction. It answers 1, not 7.
- **Taking away pairs of multiples, not exact counts.** Ask: "At 1, how many times does the pair 4 and 8 come off?" Let them run `twos-and-four`.
- **Keeping the counts in 32 bits.** Ask: "How many pairs do 100,000 ones make?" In C++ or Java, let them run `max-size-ones` with 32-bit counts.

## Prerequisites

- Counting with an array, one slot per value.
- The greatest common divisor, and what a multiple is.
- Running totals (prefix sums).
- Binary search for the first value above a limit.
