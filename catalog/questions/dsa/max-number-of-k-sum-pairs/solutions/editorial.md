## Search for a partner again and again

Look through the values still in the list for any two that add up to `k`, remove them, and repeat until no such pair is left. Any pair you remove takes one value from each of two groups that only pair with each other, so no choice of pair can cost you a later one. Each round checks every pair of values, and there can be about n/2 rounds. That is O(n³) time and O(n) extra space for the working copy. Far too slow for 100,000 values.

## Sort, then close in from both ends

Sort the values. Put one pointer on the smallest value and one on the largest. If their sum is `k`, count a pair and move both pointers inward. If the sum is below `k`, the smallest value can't reach `k` with anything still in the list, so move the low pointer up. If the sum is above `k`, move the high pointer down. Sorting takes O(n log n) time, and the scan is linear. The sorted copy takes O(n) extra space.

## Count each value, then pair the counts

Count how many copies each value has. A value `x` can only pair with `k − x`, so the pairs between the two groups depend only on their sizes: `min(count(x), count(k − x))`. Count each pair of groups once, from the smaller side. A value equal to half of `k` pairs only with its own copies, so it adds half its count, rounded down.

On the first example, `[7, 3, 5, 1, 9, 5]` with `k = 10`, the counts are 7 once, 3 once, 5 twice, 1 once and 9 once. The pair 1 and 9 gives `min(1, 1) = 1`. The pair 3 and 7 gives `min(1, 1) = 1`. The value 5 is its own partner, so it adds `2 // 2 = 1`. The total is 3.

Each value is visited once after counting, so this takes O(n) time and O(n) extra space.
