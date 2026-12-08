A rectangular cake is `h` units tall and `w` units wide. Some straight cuts run across the whole cake, each one at a distance from the top given in `horizontal_cuts`. Other straight cuts run down the whole cake, each one at a distance from the left edge given in `vertical_cuts`. The cuts can come in any order.

Once every cut is made, the cake falls apart into rectangular pieces. Return the area of the largest piece, modulo `10^9 + 7`.

## Constraints

- `2 <= h, w <= 10^9`
- `1 <= horizontal_cuts.length <= min(h - 1, 10^5)`
- `1 <= vertical_cuts.length <= min(w - 1, 10^5)`
- `1 <= horizontal_cuts[i] < h`
- `1 <= vertical_cuts[i] < w`
- All values in `horizontal_cuts` are distinct.
- All values in `vertical_cuts` are distinct.
