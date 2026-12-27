function matrixRankTransform(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const cells = [];
    for (let r = 0; r < m; r++)
        for (let c = 0; c < n; c++) cells.push([matrix[r][c], r, c]);
    cells.sort((a, b) => a[0] - b[0]);

    // Nodes 0..m-1 are rows, m..m+n-1 are columns.
    const parent = Array.from({ length: m + n }, (_, i) => i);
    const lastRank = new Array(m + n).fill(0);
    const rootOf = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    const answer = Array.from({ length: m }, () => new Array(n).fill(0));
    let start = 0;
    while (start < cells.length) {
        const value = cells[start][0];
        let end = start;
        while (end < cells.length && cells[end][0] === value) end++;
        // Equal cells in one row or column must share a rank, so each cell joins its row to its column.
        for (let k = start; k < end; k++) {
            const r = cells[k][1], c = m + cells[k][2];
            parent[rootOf(r)] = rootOf(c);
        }
        // For each group, the largest rank used so far in any of its rows and columns.
        const best = new Map();
        for (let k = start; k < end; k++) {
            const r = cells[k][1], c = m + cells[k][2];
            const root = rootOf(r);
            const seen = best.has(root) ? best.get(root) : 0;
            best.set(root, Math.max(seen, lastRank[r], lastRank[c]));
        }
        for (let k = start; k < end; k++) {
            const r = cells[k][1], c = cells[k][2];
            const bar = best.get(rootOf(r));
            const newRank = bar + 1;
            answer[r][c] = newRank;
            lastRank[r] = newRank;
            lastRank[m + c] = newRank;
        }
        // Undo the joins: the next value makes its own.
        for (let k = start; k < end; k++) {
            parent[cells[k][1]] = cells[k][1];
            parent[m + cells[k][2]] = m + cells[k][2];
        }
        start = end;
    }
    return answer;
}
