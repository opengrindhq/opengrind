function regionsBySlashes(grid) {
    const n = grid.length;
    const TOP = 0, RIGHT = 1, BOTTOM = 2, LEFT = 3;
    const parent = Array.from({ length: 4 * n * n }, (_, x) => x);
    let count = 4 * n * n;

    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const join = (a, b) => {
        const ra = find(a), rb = find(b);
        if (ra !== rb) {
            parent[ra] = rb;
            count--;
        }
    };
    const tri = (i, j, side) => 4 * (i * n + j) + side;

    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const c = grid[i][j];
            if (c === "/") {
                join(tri(i, j, TOP), tri(i, j, LEFT));
                join(tri(i, j, BOTTOM), tri(i, j, RIGHT));
            } else if (c === "\\") {
                join(tri(i, j, TOP), tri(i, j, RIGHT));
                join(tri(i, j, LEFT), tri(i, j, BOTTOM));
            } else {
                join(tri(i, j, TOP), tri(i, j, RIGHT));
                join(tri(i, j, TOP), tri(i, j, BOTTOM));
                join(tri(i, j, TOP), tri(i, j, LEFT));
            }
            if (j + 1 < n) join(tri(i, j, RIGHT), tri(i, j + 1, LEFT));
            if (i + 1 < n) join(tri(i, j, BOTTOM), tri(i + 1, j, TOP));
        }
    }
    return count;
}
