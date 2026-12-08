/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumVisitedCells(grid) {
    const m = grid.length, n = grid[0].length;
    // Each row and column keeps pointers that skip past cells already reached, so every cell is found once.
    const rowNext = Array.from({ length: m }, () => Array.from({ length: n + 1 }, (_, j) => j));
    const colNext = Array.from({ length: n }, () => Array.from({ length: m + 1 }, (_, i) => i));

    const find = (nxt, x) => {
        let root = x;
        while (nxt[root] !== root) root = nxt[root];
        while (nxt[x] !== root) {
            const following = nxt[x];
            nxt[x] = root;
            x = following;
        }
        return root;
    };
    const mark = (i, j) => {
        rowNext[i][j] = j + 1;
        colNext[j][i] = i + 1;
    };

    mark(0, 0);
    // A plain array with a read pointer works as the queue: each cell is pushed once.
    const queue = [[0, 0, 1]];
    for (let head = 0; head < queue.length; head++) {
        const [i, j, cells] = queue[head];
        if (i === m - 1 && j === n - 1) return cells;
        const jump = grid[i][j];
        for (let k = find(rowNext[i], j + 1); k <= Math.min(n - 1, j + jump); k = find(rowNext[i], k + 1)) {
            mark(i, k);
            queue.push([i, k, cells + 1]);
        }
        for (let r = find(colNext[j], i + 1); r <= Math.min(m - 1, i + jump); r = find(colNext[j], r + 1)) {
            mark(r, j);
            queue.push([r, j, cells + 1]);
        }
    }
    return -1;
}
