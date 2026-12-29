## Pattern

Turn a choice of pairs into a count of work, then answer range totals with prefix sums over blocks of equal values.

## Key insight

Every number needs a fixed number of divisions by 4, and one operation does two of them. A range therefore takes half its total, rounded up. The counts stand in blocks that start at powers of 4, so a total up to any number is one stored value plus one multiplication.

## Questions that lead there

1. Show `question`. What does one operation change, and what stays the same?
2. Take only the number 16. How many times must it be divided before it is 0? Does the plan for the other numbers change that?
3. Show `every-division`, then step through it. At the end of each range, ask: what is the fewest operations this could take?
4. What could stop us from reaching that number? Which two picks are not allowed?
5. Show `share-out`, then step through it. Why does no column hold the same number twice?
6. In the last range, 16 needs three of the five divisions. Could the largest number ever need more than half, rounded up?
7. A range can hold a billion numbers. Which numbers need the same count of divisions? Where does the count change?
8. Show `staircase`, then step through it. Which part is read from the table, and which part is worked out?
9. We can find the total from 1 up to any number. How do two of those give the total for one range? Show `subtract`, then step through it.
10. What is the second total when the range starts at 1?

## Traps

- **Halving and rounding down.** Ask: "The numbers 1, 2 and 3 need three divisions. After one operation, what is left?" Let them run `odd-digit-total`.
- **Removing the total up to l.** Ask which number of the range has gone missing. Let them run `example-2`.
- **Putting 16 in the block of 4 to 15.** Ask how many divisions 16 needs, and how many 15 needs. Let them run `block-edge`.
- **Halving once, after adding all the queries.** Ask whether two ranges can share an operation. Try 1 to 3 asked twice: each needs two operations, four in all, not three. Let them run `short-queries`.
- **A 32-bit sum.** Ask how large the answer gets for two ranges from 1 to a billion. Let them run `sum-past-32-bits`.

## Prerequisites

- Whole-number division, rounded down.
- Prefix sums: a range's total as the difference of two totals.
- Powers of 4.
