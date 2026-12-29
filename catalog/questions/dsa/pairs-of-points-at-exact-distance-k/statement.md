You get a list of points on a flat plane. Point `i` is `coordinates[i] = [x, y]`. You also get an integer `k`.

The distance between two points is the XOR of their x values plus the XOR of their y values. XOR compares two numbers bit by bit and keeps a 1 where the bits differ. So 1 XOR 3 is 2, because `01` and `11` differ only in the first bit.

Count the pairs of points that are at distance exactly `k` from each other. A pair is two different positions in the list, and it counts once, whichever point comes first. Several points can share a spot, and points on the same spot are at distance 0.

Return that count.

<figure data-figure="question"></figure>

## Constraints

- `2 <= coordinates.length <= 50000`
- `coordinates[i].length == 2` and `0 <= coordinates[i][0], coordinates[i][1] <= 10^6`
- `0 <= k <= 100`
