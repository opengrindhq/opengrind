## Check every pair

Any two positions `i < j` form a pair. Check each one: add the two numbers, and count the pair when the sum lies between `lower` and `upper`. A list of 100,000 numbers has about 5 billion pairs, so this is O(n²) time and O(1) space. It is correct, and fine for a short list.

## Sort, then count from both ends

Sorting the numbers does not change how many pairs are fair, so sort first.

First count the pairs whose sum is at most a limit. Put one pointer on the smallest number and one on the largest. If those two sum to at most the limit, the smallest number pairs with every number from its right neighbour up to the largest, because each of those sums is at most the two-end sum. Add those pairs and move the left pointer right. If the two sum to more than the limit, the largest number cannot pair with anything left, so move the right pointer left.

Do this once for `upper`, once for `lower - 1`, and subtract.

On `nums = [2, 5, -1, 4, 3, 5]`, `lower = 4`, `upper = 7`, the sorted list is `[-1, 2, 3, 4, 5, 5]`. Counting pairs with sum at most 7:

| Left value | Right value | Sum | Action | Pairs added |
|---|---|---|---|---|
| -1 | 5 | 4 | count, move left | 5 |
| 2 | 5 | 7 | count, move left | 4 |
| 3 | 5 | 8 | move right | 0 |
| 3 | 5 | 8 | move right | 0 |
| 3 | 4 | 7 | count, move left | 1 |

The total is 10. For `lower - 1 = 3` the pairs are -1 + 2, -1 + 3 and -1 + 4, which is 3. So the answer is 10 - 3 = 7.

Each step moves one pointer, so a count takes n steps. Overall the cost is O(n log n) time for the sort and O(n) space for the sorted copy.
