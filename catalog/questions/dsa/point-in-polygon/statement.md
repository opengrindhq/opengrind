A fence is a polygon with `N` corners. Corner `i` is at (`xs[i]`, `ys[i]`), and the corners are listed in order around the fence, in either direction. A straight edge joins each corner to the next, and the last corner to the first. The fence never crosses itself, but it can have notches.

An animal stands at (`px`, `py`). Return 1 if it is inside the fence or on it, and 0 otherwise.

With one corner, the fence is a single point. With two, it is a line segment. Then the only way to get 1 is to stand on it.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 2000`, and `xs` and `ys` both have `N` integers
- `-10^4 <= xs[i], ys[i], px, py <= 10^4`
