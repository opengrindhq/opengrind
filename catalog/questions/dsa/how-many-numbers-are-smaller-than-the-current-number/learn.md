## Pattern

Count by value, then keep a running total over the values in order (a prefix sum).

## Key insight

With one counter for each value, in order, the counters to the left of a value hold exactly the numbers smaller than it. One walk adds them up for every value.

## Questions that lead there

1. Show `question`. Pick the 9. What do you compare it with, and what is its answer?
2. How would you answer every position with no cleverness? Show `every-pair`, then step through it.
3. What was the same in the passes for the three 2s? How many comparisons is this for 500 numbers?
4. If equal numbers share one answer, how many different answers can there be when values run from 0 to 100?
5. What would you store for each value? Show `tally`, then step through it.
6. Point at the slot for 9. Which counters hold the numbers smaller than 9?
7. How do you get that sum for every slot without adding from the start each time? Show `add-up`, then step through it.
8. At a value, which comes first: writing the total down, or adding its own counter? Why?
9. How do you get from slots back to the order of the list? Show `read-off`, then step through it.

## Traps

- **Counting equal numbers.** They add the value's own counter before writing the total, or compare with "smaller or equal". Ask whether a number is smaller than itself. Let them run `all-sevens`.
- **Counting different values.** Ask what happens when two smaller numbers share a value. Let them run `repeated-smaller`.
- **Keeping the last sorted position.** They sort a copy and keep the last place of each value, not the first. Ask which copy has only smaller numbers before it. Let them run `all-sevens`.
- **One slot too few.** They make 100 slots. Ask how many integers there are from 0 to 100. Let them run `zero-and-top`.

## Prerequisites

- Lists and loops.
- Using a value as an index into a list of counters.
