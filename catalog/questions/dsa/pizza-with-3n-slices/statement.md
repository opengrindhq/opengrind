A round pizza is cut into `3n` slices. `slices` lists their sizes in clockwise order. The pizza is round, so the last slice touches the first.

You, Alice and Bob share it in rounds until no slices are left. In each round:

1. You take any slice that is still left.
2. Alice takes the nearest slice left on the anticlockwise side of your pick.
3. Bob takes the nearest slice left on the clockwise side of your pick.

<figure data-figure="question"></figure>

Each round removes three slices, so there are `n` rounds. Return the largest total size you can take.

## Constraints

- `slices.length == 3 * n` for some whole number `n >= 1`.
- `3 <= slices.length <= 500`
- `1 <= slices[i] <= 1000`
- Slices may have the same size.
