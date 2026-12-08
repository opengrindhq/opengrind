You are given a row of whole numbers. Cut out one block of neighbouring values, possibly none at all, so that what remains reads from smallest to largest. Equal neighbours are allowed. Once the block is gone, the values on either side of it sit next to each other.

Removing every value is allowed, and a row with one value or none is in order. Return the number of values in the shortest block that does the job.

## Constraints

- `1 <= arr.length <= 10^5`
- `0 <= arr[i] <= 10^9`
