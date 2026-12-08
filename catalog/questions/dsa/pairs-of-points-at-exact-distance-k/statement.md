You get a list of points on a flat plane. Point `i` is `coordinates[i] = [x, y]`, with whole-number coordinates. You also get a whole number `k`.

The distance between two points is the XOR of their x values plus the XOR of their y values. XOR is the bitwise exclusive-or of two whole numbers.

Count the pairs of points that are at distance exactly `k` from each other. A pair is two points at different positions in the list, and each pair counts once, whichever point comes first. Two points on the same spot are at distance 0 from each other.

Return that count.

## Constraints

- `2 <= coordinates.length <= 50000`
- `coordinates[i].length == 2` and `0 <= coordinates[i][0], coordinates[i][1] <= 10^6`
- `0 <= k <= 100`
