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
    const reach = (i, j) => {
        rowNext[i][j] = j + 1;
        colNext[j][i] = i + 1;
    };

    reach(0, 0);
    // A plain array with a read pointer works as the queue: each cell is pushed once.
    const queue = [[0, 0, 1]];
    for (let head = 0; head < queue.length; head++) {
        const [i, j, cells] = queue[head];
        if (i === m - 1 && j === n - 1) return cells;
        const jump = grid[i][j];
        const farRight = Math.min(n - 1, j + jump);
        const firstRight = find(rowNext[i], j + 1);
        for (let k = firstRight; k <= farRight; k = find(rowNext[i], k + 1)) {
            reach(i, k);
            queue.push([i, k, cells + 1]);
        }
        const farDown = Math.min(m - 1, i + jump);
        const firstDown = find(colNext[j], i + 1);
        for (let r = firstDown; r <= farDown; r = find(colNext[j], r + 1)) {
            reach(r, j);
            queue.push([r, j, cells + 1]);
        }
    }
    return -1;
}
