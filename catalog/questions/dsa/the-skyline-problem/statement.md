Buildings stand on flat ground. Each one is a solid block, given as `[left, right, height]`: it covers the ground from `left` to `right` and is `height` tall. The list is sorted by `left`. Buildings may overlap, touch or have the same `left`.

Seen from far away, the buildings merge into one shape. Return the outline of that shape as a list of key points `[x, y]`, sorted by `x`.

<figure data-figure="question"></figure>

- Walk along the outline from left to right. Each time its height changes, record a key point: the position `x` of the change and the new height `y`.
- Where the outline comes down to the ground, `y` is 0. The last key point is always like this, at the right edge of the building that ends last.
- Where the height stays the same, record nothing. Two key points in a row never have the same height.

## Constraints

- `1 <= buildings.length <= 10^4`
- `0 <= left < right <= 2^31 - 1`
- `1 <= height <= 2^31 - 1`
- `buildings` is sorted by `left` in non-decreasing order.
