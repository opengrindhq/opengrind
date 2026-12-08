## Pattern

Turn the problem into a running total, then count how many earlier positions had a total that makes the piece right.

## Key insight

The number of odd values between two positions is the difference of two running totals. So a piece is nice when its right end's total is k more than its left end's total. Keep a count of how often each total has appeared so far, and each position becomes a single lookup.

## Questions that lead there

1. Only the odd values matter. How could you turn the list into something easier to count?
2. If you know the running total at two positions, how many odd values lie between them?
3. For a fixed right end, which left ends give exactly k odd values?
4. Do you need to look at each left end one by one, or could you remember how many have each total?
5. What total should the table hold before the first value is read?
6. So at each position, what do you add to the answer and what do you record?

## Traps

- **Counting at least k.** Ask whether a piece with more odd values than k should count. Let them run `one-odd-trap`.
- **Leaving out the empty start.** Ask which pieces start at the first value and what they match. Let them run `prefix-trap`.

## Prerequisites

- Running totals over an array.
- Counting with a map or a table.
- Odd and even values, and the remainder after dividing by two.
