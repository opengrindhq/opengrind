/**
 * @param {number} n
 * @param {number} m
 * @param {number[][]} positions
 * @return {number[]}
 */
function countIslands(n, m, positions) {
    const parent = new Map();
    const find = (x) => {
        while (parent.get(x) !== x) {
            parent.set(x, parent.get(parent.get(x)));
            x = parent.get(x);
        }
        return x;
    };
    const answers = [];
    let islands = 0;
    for (const [r, c] of positions) {
        const cell = r * m + c;
        if (!parent.has(cell)) {
            parent.set(cell, cell);
            let joins = 0;
            for (const [nr, nc] of [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]]) {
                if (nr < 0 || nr >= n || nc < 0 || nc >= m) continue;
                const other = nr * m + nc;
                if (!parent.has(other)) continue;
                const a = find(cell), b = find(other);
                if (a !== b) {
                    parent.set(a, b);
                    joins++;
                }
            }
            islands += 1 - joins;
        }
        answers.push(islands);
    }
    return answers;
}
