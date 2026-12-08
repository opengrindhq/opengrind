A row of buildings stands on flat ground. Building `i` is a solid block that runs from `left[i]` to `right[i]` along the ground, and it is `height[i]` tall. The input gives each one as `[left, right, height]`, and the list is sorted by `left`.

Seen from far away, the buildings make one silhouette, with a stepped outline along the top. Return that outline as a list of key points `[x, y]`, sorted by `x`.

Walk the outline from left to right. Each time its height changes, record the position where the change happens and the new height. Where the outline drops to the ground between two blocks, record a height of 0 at that position. The last key point always has height 0, at the right edge of the rightmost building.

If the height does not change at some position, record nothing there. Two key points in a row never share the same height, and no position appears in more than one key point.

## Constraints

- `1 <= buildings.length <= 10^4`
- `0 <= left < right <= 2^31 - 1`
- `1 <= height <= 2^31 - 1`
- `buildings` is sorted by `left` in non-decreasing order.
