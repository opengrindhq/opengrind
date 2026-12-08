A falling object is released straight down from the x coordinate `start`, very high above the ground. Below it are some props, given as `props`. Each prop is a straight segment that is neither horizontal nor vertical. Each prop is a four-number list, [x1, y1, x2, y2], where (x1, y1) is its left end and (x2, y2) is its right end, so x1 is less than x2. No two props intersect or touch.

When the object lands on a prop, it slides down that prop to whichever of its two ends is lower, then falls straight down from there. A prop is hit when the object's x coordinate lies between the prop's two x values, ends included, and the prop is below the object at that x. If more than one prop is hit, the object lands on the highest one. Once it has slid off a prop, that prop can no longer stop it. The object keeps falling this way until no prop is below it, and then it reaches the water on the ground.

Return the x coordinate where the object reaches the water.

## Constraints

- `0 <= start <= 10^4`
- `0 <= props.length <= 1000`
- Each prop is `[x1, y1, x2, y2]` with `0 <= x1 < x2 <= 10^4` and `1 <= y1, y2 <= 10^4`.
- `y1` is not equal to `y2`.
- No two props intersect or touch.
