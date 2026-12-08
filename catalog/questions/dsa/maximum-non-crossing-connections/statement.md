You are given two arrays `a` and `b`, each holding `n` distinct integers. Pair `a[i]` with `b[i]` for every index `i`. You may not re-pair values. Draw each pair as a segment that runs from the point `a[i]` on a top line down to the point `b[i]` on a bottom line.

Return the largest number of pairs you can keep so that no two kept segments cross. Two segments cross when one starts to the left of the other on the top line but ends to the right of it on the bottom line.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of both arrays
- Each array holds distinct integers, and `0 <= a[i], b[i] <= 10^9`
