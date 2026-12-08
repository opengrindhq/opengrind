## Scan every element

Walk the array from left to right. Each value at most `x` becomes the floor, so the last one seen is the largest. The first value at least `x` is the ceiling. Keep that first one and ignore the rest.

This is correct because the array is sorted. It takes O(n) time and O(1) space. It is fine for one query, but it reads every element.

## Search for the first value at least `x`

Because the array is sorted, the values below `x` come first and the values at least `x` come after. Find the first position where the value is at least `x`, by halving the range until the boundary is pinned down. That value is the ceiling.

The floor is the value just before that position. The one exception: if the ceiling is `x` itself, the floor is `x` too.

Take `nums = [4, 9, 15, 22, 30]` and `x = 12`. The range starts as positions 0 to 5. The middle, position 2, holds 15, which is not below 12, so the range becomes 0 to 2. The middle, position 1, holds 9, which is below 12, so the range becomes 2 to 2. The boundary is position 2. The ceiling is 15. The value at position 2 is not 12, so the floor is the value before it, 9. The answer is `[9, 15]`.

This takes O(log n) time and O(1) space.
