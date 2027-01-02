An object is released at the x coordinate `start`, higher than every prop, and falls straight down. Below it are some props, given as `props`. Each prop is a straight slanted segment, never horizontal or vertical, written as `[x1, y1, x2, y2]`. Its left end is (x1, y1) and its right end is (x2, y2), and the y values are heights above the water. No two props cross or touch.

- **Landing.** The object lands on the first prop it meets on the way down. A prop covers every x from `x1` to `x2`, both ends included. If several props are under the object, it meets the highest one first.
- **Sliding.** The object slides to the lower end of that prop, then falls straight down from there. The prop it just left can't stop it again.

This repeats until no prop is under the object, and it falls into the water.

The picture shows the second example, with the props named A, B and C in list order.

<figure data-figure="question"></figure>

Return the x coordinate where the object reaches the water. If it never lands on a prop, that is `start`.

## Constraints

- `0 <= start <= 10^4`
- `0 <= props.length <= 1000`
- Each prop is `[x1, y1, x2, y2]` with `0 <= x1 < x2 <= 10^4` and `1 <= y1, y2 <= 10^4`.
- `y1` is not equal to `y2`.
- No two props intersect or touch.
