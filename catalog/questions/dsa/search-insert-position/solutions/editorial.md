## Scan from the front

Walk the list from the first position. The first value that is not smaller than the target is the place to stop: if the value matches, that is the index; if the value is bigger, that is where the target would go. If no value is big enough, the target goes at the end. This is correct because the list is sorted. It takes O(n) time and O(1) space. It works fine at this size, but the question asks for O(log n), so it does not meet the brief.

## Narrow a range of positions

Keep two ends, `lo` and `hi`, around the positions that could still be the answer. Look at the middle position. If its value is smaller than the target, the answer must be after it, so move `lo` past it. Otherwise the answer is that spot or before it, so move `hi` onto it. Each check throws away half of the remaining positions. The loop ends when `lo` meets `hi`, and that position is the answer. The search runs in O(log n) time and O(1) space.

On `nums = [2, 4, 6, 8]` with target `5`, the range starts as `[0, 4)`. The middle is index 2 (value 6), which is not smaller than 5, so `hi` becomes 2. The middle of `[0, 2)` is index 1 (value 4), which is smaller than 5, so `lo` becomes 2. Now `lo` equals `hi`, so the answer is index 2.
