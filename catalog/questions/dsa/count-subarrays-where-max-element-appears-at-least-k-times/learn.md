## Pattern

Count the subarrays by where they end. For each end, one sum says how many starts work. It is a form of sliding window.

## Key insight

Only copies of the largest value of the whole list matter. For a fixed end, the k-th newest copy is the last start that works. Every start before it works too, so an end adds that copy's position plus one.

## Questions that lead there

1. Show `question`. Which value matters here, and which subarrays hold it at least twice?
2. How would you count them with no cleverness at all? Show `every-subarray`, then step through it.
3. How many subarrays is that for 100,000 numbers?
4. Look at one row. Once a cell is green, why does the row stay green?
5. Now look down one column, so the end stays put. Where are the green cells, and where do they stop?
6. For one end, walk back and count copies. Which copy is the last one you can't leave out?
7. If that copy is at position 3, how many starts work? What if you run out of copies before you reach k?
8. So what do you need to remember about the copies? Show `copy-positions`, then step through it.
9. At end 6 a 2 arrives. Why does the column still add 5?
10. A friend adds the position itself, not one more. Which subarrays go missing? Show `start-left-out`, then step through it.

## Traps

- **Leaving out the start on the copy.** Ask: "With 5, 5 and k = 1, how many subarrays end at the second 5?" Let them run `off-by-one-trap`.
- **Counting any repeated value.** Ask whether the 2s matter in 2, 2, 2, 9 when k is 3. Let them run `two-values-trap`.
- **Keeping the total in 32 bits.** Ask how many subarrays 100,000 equal numbers have. Let them run `all-top`.

## Prerequisites

- A single pass with a running total.
- Finding the largest value of a list.
- Reading a list from its back.
- Counting the positions from 0 to `p`: there are `p + 1`.
