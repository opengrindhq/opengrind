A fence is drawn as a polygon with `N` vertices. Vertex `i` is at (`xs[i]`, `ys[i]`), and the vertices are given in order around the outline. Each vertex joins the next one, and the last joins back to the first. The outline never crosses itself. With one vertex the fence is a single point. With two it is a segment.

An animal stands at (`px`, `py`). A point on the fence counts as inside it.

Return 1 if the animal is inside the fence or on it, and 0 otherwise.

## Constraints

- `1 <= N <= 2000`, so `xs` and `ys` both have `N` values
- `-10^4 <= xs[i], ys[i], px, py <= 10^4`
