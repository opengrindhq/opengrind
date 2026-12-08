Compare two whole numbers in binary, with leading zeros added so both have the same width. The Hamming distance between two numbers is the count of bit positions where their digits differ.

Given a list of numbers, return the sum of the Hamming distances over every pair of positions `i < j`. Two equal numbers at different positions still form a pair, and they add 0.

## Constraints

- `1 <= nums.length <= 10^4`
- `0 <= nums[i] <= 10^9`
- The result always fits in a signed 32-bit integer.
