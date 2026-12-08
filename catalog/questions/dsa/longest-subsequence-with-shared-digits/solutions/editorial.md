## Compare every pair

Let `dp[i]` be the longest valid subsequence that ends with `nums[i]`. Then `dp[i]` is one more than the largest `dp[j]` over earlier positions `j` whose number shares a digit with `nums[i]`, or 1 if there is none. Checking every earlier position is correct. Each check compares two small digit sets, but for 100,000 numbers there are about 5 billion pairs: O(n^2) time, O(n) space.

## Best length for each digit

Two numbers that share a digit can sit next to each other. So instead of looking back at every earlier number, keep ten values, one for each digit 0 through 9: the longest valid subsequence that ends with a number containing that digit.

For a new number `x`, its best predecessor is the largest of those ten values for the digits in `x`. Add one to get the length for `x`, then record that length under each digit of `x`.

Why is this enough? Any earlier number that shares a digit with `x` shares some digit d with it, and that chain is already stored under d. So the largest value among `x`'s digits covers every possible predecessor.

Walk through `nums = [12, 7, 25, 51, 8]`. All slots start at 0.

| Number | Digits | Length | Slots after |
|---|---|---|---|
| 12 | 1, 2 | 1 | digits 1 and 2 become 1 |
| 7 | 7 | 1 | digit 7 becomes 1 |
| 25 | 2, 5 | 2 (from slot 2) | digits 2 and 5 become 2 |
| 51 | 5, 1 | 3 (from slot 5) | digits 5 and 1 become 3 |
| 8 | 8 | 1 | digit 8 becomes 1 |

The longest length seen is 3.

Each number has at most 10 digits, so each step does constant work: O(n) time and O(1) space, since there are always ten slots.
