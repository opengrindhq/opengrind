## List every sum and sort

Write down the sum of every contiguous piece. For `n` elements there are `n * (n + 1) / 2` of them. Sort the list, add up positions `left` to `right`, and take the result modulo 10^9 + 7.

This is correct for any input. But with 1000 elements it stores about half a million sums and sorts them, which is O(n² log n) time and O(n²) space.

## Count how many sums equal each value

Every element is at most 100, so any sum is at most 100 × 1000 = 100,000. That is small enough to count instead of store.

1. Make a counting array `count`, where `count[v]` is how many contiguous pieces sum to `v`.
2. Walk the values from smallest to largest, keeping `seen`, the number of sums passed so far. A value with count `c` fills positions `seen + 1` to `seen + c` in the sorted list.
3. Add `v` times the number of those positions that lie between `left` and `right`. Then move `seen` past this value.

Why it works: all sums equal to `v` sit together in the sorted list, so each value owns one block of positions. Only the part of the block inside the window contributes.

On the example `nums = [1, 3, 2, 1]` with `left = 3` and `right = 7`, the counts are: 1 appears twice, 2 once, 3 twice, 4 once, 5 once, 6 twice, 7 once. Value 1 fills positions 1 and 2, outside the window. Value 2 fills position 3, so it adds 2. Value 3 fills 4 and 5, adding 6. Value 4 fills 6, adding 4. Value 5 fills 7, adding 5. The total is 2 + 6 + 4 + 5 = 17.

Complexity: O(n²) to fill the counts, plus O(S) to walk them, where S is the sum of all elements, at most 100,000. The count array takes O(S) space.
