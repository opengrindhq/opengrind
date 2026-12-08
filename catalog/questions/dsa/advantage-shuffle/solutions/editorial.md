## Scan for the smallest winner

Go through the positions from the weakest opponent up. For each one, look through the unused numbers from the smallest up, and take the first that beats the opponent. If none does, take the smallest unused number. Each step scans the list, so the whole job is O(n^2) time, with O(n) space for the list of unused numbers.

Taking the smallest winner is safe. The stronger opponents still have the bigger numbers to choose from. The scan is correct but too slow for 100,000 positions.

## Sort, then match the strongest opponents first

Sort nums1 into a list. Visit the positions from the strongest opponent down, and keep two pointers on the list: one at the largest unused number, one at the smallest.

For each opponent, look at the largest unused number. If it beats the opponent, use it there. If it doesn't, no unused number can beat this opponent, so this position is lost. Spend the smallest unused number on it, since it is the least useful for a later win. Sorting takes O(n log n) time, and the walk takes O(n).

Walk through the second example, nums1 = [5, 5, 8, 0] and nums2 = [5, 1, 6, 3]. Sorted, nums1 is [0, 5, 5, 8]:

| Opponent (position) | Largest unused | Beats it? | Number used | Advantage so far |
|---|---|---|---|---|
| 6 (position 2) | 8 | yes | 8 | 1 |
| 5 (position 0) | 5 | no | 0, the smallest | 1 |
| 3 (position 3) | 5 | yes | 5 | 2 |
| 1 (position 1) | 5 | yes | 5 | 3 |

The result is [0, 5, 8, 5], with 3 wins.
