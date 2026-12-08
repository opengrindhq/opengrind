A round pizza is cut into `3n` slices. Their sizes are listed in `slices`, in clockwise order around the pizza.

You, Alice and Bob share the pizza in rounds, until no slices are left. In each round:

- You take any slice that is still left.
- Alice takes the nearest slice still left on your pick's anticlockwise side.
- Bob takes the nearest slice still left on your pick's clockwise side.

Each round removes three slices, so there are `n` rounds. Return the largest total size of the slices you can take.

## Constraints

- `slices.length == 3 * n` for some whole number `n >= 1`.
- `3 <= slices.length <= 500`
- `1 <= slices[i] <= 1000`
