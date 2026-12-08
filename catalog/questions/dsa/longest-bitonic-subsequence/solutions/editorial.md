## Try every subsequence

Each subset of positions is a candidate. Keep the ones whose values strictly rise, then strictly fall, and return the largest size. That is correct, but there are 2 to the power `n` subsets, so it is hopeless for `n` near 1000: O(2^n * n) time.

## Longest rise and longest fall at every element

Every bitonic sequence has one top element. The part before the top is a strictly rising run ending there. The part after it is a strictly falling run starting there. So for each element, measure both sides and add them, counting the top once.

Let `rise[i]` be the longest strictly rising run that ends at element `i`. Let `fall[i]` be the longest strictly falling run that starts at element `i`. Each one is found by looking at the elements on one side. The answer is the largest `rise[i] + fall[i] - 1`.

On the example `arr = [2, 5, 3, 8, 6, 1]`:

| Index | Value | rise | fall | rise + fall - 1 |
|---|---|---|---|---|
| 0 | 2 | 1 | 2 | 2 |
| 1 | 5 | 2 | 3 | 4 |
| 2 | 3 | 2 | 2 | 3 |
| 3 | 8 | 3 | 3 | 5 |
| 4 | 6 | 3 | 2 | 4 |
| 5 | 1 | 1 | 1 | 1 |

The largest value is 5, at the top 8. Two nested loops over the array give O(n^2) time and O(n) space.
