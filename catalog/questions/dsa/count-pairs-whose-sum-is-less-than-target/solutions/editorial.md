## Check every pair

Any two positions `i < j` form a pair. Check each one: if the two numbers sum to less than the target, count it. There are `n * (n - 1) / 2` pairs, so this is O(n^2) time with O(1) extra space.

With at most 50 numbers that is only about 1,225 pairs, so this method is fast enough at these limits. Say so when you use it. The sorted method is the one to know, because it still works when `n` is much larger.

## Sort, then sweep from both ends

Sort a copy of the numbers. Put one pointer at the left end and one at the right end.

When the two numbers under the pointers sum to less than the target, look at the left number. Every position between the left pointer and the right pointer pairs with it, and each of those sums is smaller still, because the numbers are sorted. So all of those pairs count. Add the gap `right - left` to the count, and move the left pointer one step in.

When the sum is not less than the target, the right number is too big for any pair starting at the left pointer. Move the right pointer one step in.

Stop when the pointers meet. Sorting takes O(n log n) time, and the sweep takes O(n). The copy takes O(n) space.

Walk through `[4, -2, 7, 0]` with a target of 5. Sorted, it is `[-2, 0, 4, 7]`. Left `-2` and right `7` sum to 5, which is not less than 5, so move the right pointer to `4`. Now `-2 + 4 = 2` counts, adding `2 - 0 = 2`. Move left to `0`. Then `0 + 4 = 4` counts, adding `2 - 1 = 1`. The total is 3.
