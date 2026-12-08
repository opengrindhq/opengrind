## Pattern

Build candidates in order from short to long, reusing the last digit of each one you already have.

## Key insight

Every jumping number is a shorter jumping number with one valid digit added on the right. Children of a number are larger than it, and children of a smaller number all come before children of a larger one. So if you process numbers in the order they were made, the output is already sorted.

## Questions that lead there

1. Take the number 5. Which numbers can you make by adding one digit on its right so the rule still holds?
2. Is every such number bigger than 5? Is it bigger than the children of 4?
3. If you check every number up to n, how many checks is that for n near a billion?
4. Can you build only the valid numbers instead? What do you need to remember about each one?
5. Which numbers do you start from, and what should happen when a number is above n?

## Traps

- **Stepping down is missing.** Ask which digits can come after a 1. Let them run `upward-trap`.
- **Output in search order.** Ask what order the numbers come out in. Let them run `unsorted-trap`.
- **Wrapping 9 back to 0.** Ask whether 9 and 0 count as differing by 1. Let them run `nine-zero-trap`.
- **Extending zero.** Zero has no neighbours to check, so it should not grow. Let them run `single-digits`.

## Prerequisites

- Splitting a number into its digits.
- Using a queue to process items in order.
- Reasoning about why a sequence stays sorted as it grows.
