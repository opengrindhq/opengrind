You are given one or more intervals, in any order. Interval `i` runs from time `starts[i]` up to, but not including, time `ends[i]`. While it runs, it uses `counts[i]` resources.

<figure data-figure="question"></figure>

Return the largest total number of resources in use at any single moment.

If one interval stops at the moment another starts, the two are not in use together.

## Constraints

- `1 <= starts.length <= 10^5`
- `starts.length == ends.length == counts.length`
- `0 <= starts[i] < ends[i] <= 10^9`
- `0 <= counts[i] <= 10^4`
