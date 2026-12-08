Each interval `i` runs from time `starts[i]` up to, but not including, time `ends[i]`. While it runs, it uses `counts[i]` resources.

Return the largest total number of resources in use at any single moment. Two intervals that only touch, where one stops at the moment the other starts, are not in use together at that moment.

## Constraints

- `1 <= starts.length <= 10^5`
- `starts.length == ends.length == counts.length`
- `0 <= starts[i] < ends[i] <= 10^9`
- `0 <= counts[i] <= 10^4`
