Mountain `i` is an isosceles right triangle standing on the x-axis. Its peak is at `(x, y)`, where `x = peaks[i][0]` and `y = peaks[i][1]`. Its base runs along the x-axis from `x - y` to `x + y`.

A mountain is hidden when its peak lies inside another mountain, or on that mountain's sloping edges. Any mountain that is not hidden is visible. Two mountains with the same peak hide each other, so neither of them is visible.

Return the number of visible mountains.

## Constraints

- `1 <= peaks.length <= 10^5`
- `peaks[i].length == 2`
- `1 <= peaks[i][0] <= 10^5` and `1 <= peaks[i][1] <= 10^5`
