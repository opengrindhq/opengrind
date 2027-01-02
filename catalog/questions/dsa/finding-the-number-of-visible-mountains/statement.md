Mountain `i` is a triangle standing on the x-axis, with its peak at `(x, y)`, where `x = peaks[i][0]` and `y = peaks[i][1]`. Both sides go down one unit for every unit sideways, so its base runs from `x - y` to `x + y`. A base can start below 0.

<figure data-figure="question"></figure>

A mountain is hidden when its peak lies inside another mountain, or on that mountain's edge. Any mountain that is not hidden is visible. Mountains with the same peak hide each other, so none of them is visible.

Return the number of visible mountains.

## Constraints

- `1 <= peaks.length <= 10^5`
- `peaks[i].length == 2`
- `1 <= peaks[i][0] <= 10^5` and `1 <= peaks[i][1] <= 10^5`
