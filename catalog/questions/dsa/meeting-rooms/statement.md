A person has a list of meetings. Meeting `i` is the pair `intervals[i] = [start, end]`: the time it begins and the time it ends. The list is in no particular order.

Two meetings overlap when each one begins before the other one ends. A meeting that ends at the exact moment another begins does not overlap it, so the person can attend both.

<figure data-figure="question"></figure>

Return `true` if the person can attend every meeting without any overlap, and `false` otherwise. An empty list means there is nothing to attend, so the answer is `true`.

## Constraints

- `0 <= intervals.length <= 10^4`
- `intervals[i].length == 2`
- `0 <= start < end <= 10^6`
