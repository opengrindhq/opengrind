## Try every subsequence

Each subsequence is a choice of positions. Build every one of them, check its smallest and largest values, and count the ones that fit. This is correct, but there are 2 to the power n subsequences. Even a list of 30 numbers is already too many to check one by one.

## Try every smallest and largest pair

Sort the values. Take every pair of sorted positions i and j, with i at most j, where the smallest value a[i] and largest value a[j] fit the target. If i equals j, the subsequence is that one value, and it counts once. If i is smaller, the values strictly between them can be in or out freely, which gives 2 to the power (j - i - 1) subsequences. The loop is O(n^2) time, which is too slow for 100,000 numbers.

## Move two pointers inward

Sort the values, and put a left pointer on the smallest and a right pointer on the largest. If a[left] plus a[right] fits the target, then the left value can be the smallest of every subsequence that uses positions from left to right and includes left. Those subsequences are valid, and there are 2 to the power (right - left) of them. Add that count and move left on. If the two do not fit, the right value is too large to pair with any value from left onwards, so move right back.

Walk through example 1, nums `[1, 2, 4]` with target 5. Sorted, the pointers start at 1 and 4. Their sum is 5, which fits, so add 2 to the power 2, which is 4. Those are [1], [1, 2], [1, 4] and [1, 2, 4]. Move left to 2. Now 2 and 4 sum to 6, which is too big, so move right to 2. The pointers meet on 2 and add 2 to the power 0, which is 1, for [2]. The total is 5.

Sorting costs O(n log n) time, and the walk is O(n). The power table is O(n) space.
