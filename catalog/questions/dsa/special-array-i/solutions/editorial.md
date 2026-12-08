## Check each neighbouring pair's sum

The rule is about neighbours only. Two whole numbers have different parity exactly when their sum is odd. So walk from the second number to the end, and add each number to the one before it. If any sum is even, that pair has the same parity and the array is not special. If every sum is odd, it is.

Take `[5, 8, 3, 6]`. The pairs are `5 + 8 = 13`, `8 + 3 = 11` and `3 + 6 = 9`. Every sum is odd, so the answer is `true`.

Now take `[9, 4, 4, 1]`. The pairs are `9 + 4 = 13`, `4 + 4 = 8` and `4 + 1 = 5`. The middle sum is even, so the answer is `false` as soon as that pair is seen.

This takes O(n) time and O(1) extra space, because each pair is checked once and nothing else is stored.

## Build a parity list, then compare neighbours

Replace each number with its remainder when divided by two, which gives 0 for even and 1 for odd. Then check that each entry differs from the next one. The answer is the same, but the list of remainders is an extra array, so it uses O(n) space. The one-step sum check does the same job with less memory.
