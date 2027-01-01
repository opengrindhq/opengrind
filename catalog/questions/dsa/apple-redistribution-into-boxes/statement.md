You have `n` packs of apples and `m` empty boxes. Pack `i` holds `apple[i]` apples, and box `j` can hold up to `capacity[j]` apples.

Move every apple into a box. Apples from one pack may go into different boxes, and a box may hold apples from several packs or be only partly full.

Return the smallest number of boxes that can hold all the apples.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n == apple.length <= 50`
- `1 <= m == capacity.length <= 50`
- `1 <= apple[i], capacity[i] <= 50`
- All the boxes together can always hold all the apples.
