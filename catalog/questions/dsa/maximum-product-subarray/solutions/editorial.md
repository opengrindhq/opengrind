## Multiply out every subarray

Every subarray starts at some position and grows one value at a time. So try each start, multiply forward, and keep the best product seen. Checking every subarray is correct, but a list of 20,000 values has about 200 million of them, so this is O(n²) time and O(1) space.

## Keep the largest and smallest running product

Walk left to right. At each position, keep two numbers: the largest product of a subarray that ends here, and the smallest. The smallest matters because a negative value turns it into the largest. For a new value, the only candidates are the value itself, starting a fresh run, and each of the two running products times the value. The new largest and smallest are the biggest and smallest of those three. The answer is the largest value of the running products seen at any position.

Walk through `[4, -2, -5, 3]`. Both running products start at 4.

| Value | Candidates | Largest | Smallest | Best |
|---|---|---|---|---|
| 4 (start) | | 4 | 4 | 4 |
| -2 | -2, -8, -8 | -2 | -8 | 4 |
| -5 | -5, 10, 40 | 40 | -5 | 40 |
| 3 | 3, 120, -15 | 120 | -15 | 120 |

The answer is 120, the product of the whole list. The step at -5 is the one a single running maximum would miss: the smallest product -8 times -5 gives 40.

Each value is handled once, so the time is O(n) and the space is O(1).
