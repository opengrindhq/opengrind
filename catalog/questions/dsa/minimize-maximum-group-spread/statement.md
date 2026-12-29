You have a list of photo resolutions, `photos`, and a minimum group size `k`. Split the photos into groups. Every photo goes into exactly one group, and every group has at least `k` photos. The photos of a group can come from anywhere in the list.

The error of a group is its largest resolution minus its smallest. The error of a split is the largest error of any of its groups.

Return the smallest error a split can have.

<figure data-figure="question"></figure>

Resolutions can repeat. A split always exists, because one group can hold every photo.

## Constraints

- `1 <= k <= photos.length <= 10^4`
- `1 <= photos[i] <= 10^9`
