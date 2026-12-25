A rectangular cake is `h` units tall and `w` units wide, seen from above. You cut it in straight lines:

- Each value in `horizontal_cuts` is a cut that runs across the whole cake, at that distance from the top.
- Each value in `vertical_cuts` is a cut that runs down the whole cake, at that distance from the left edge.

The cuts in each list can come in any order.

<figure data-figure="question"></figure>

The cuts divide the cake into rectangular pieces. Return the area of the largest piece. The area can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `2 <= h, w <= 10^9`
- `1 <= horizontal_cuts.length <= min(h - 1, 10^5)`
- `1 <= vertical_cuts.length <= min(w - 1, 10^5)`
- `1 <= horizontal_cuts[i] < h`
- `1 <= vertical_cuts[i] < w`
- All values in `horizontal_cuts` are distinct.
- All values in `vertical_cuts` are distinct.
