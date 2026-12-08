You get a list `arr` of whole numbers, each at least 1, and a whole number `target`.

Pick a whole number `value` that is at least 0. Every number in `arr` that is larger than `value` is replaced by `value`. Numbers that are not larger than `value` stay as they are. Then add up the new list.

Return the `value` whose new total is closest to `target`, where closeness is the absolute difference between the two. If two values are equally close, return the smaller one.

## Constraints

- `1 <= arr.length <= 10^4`
- `1 <= arr[i], target <= 10^5`
