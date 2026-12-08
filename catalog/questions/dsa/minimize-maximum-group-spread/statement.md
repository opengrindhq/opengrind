You have a list of photo resolutions, `photos`, and a minimum group size `k`. Split the photos into groups so that every group has at least `k` photos, and each photo is in exactly one group.

The error of a group is its largest resolution minus its smallest resolution. The error of a split is the largest error of any of its groups.

Return the smallest error a split can achieve.

## Constraints

- `1 <= k <= photos.length <= 10^4`
- `1 <= photos[i] <= 10^9`
