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
        let end = start;
        while (end < cells.length && cells[end][0] === cells[start][0]) end++;
        for (let k = start; k < end; k++) {
            const r = cells[k][1], c = m + cells[k][2];
            parent[rootOf(r)] = rootOf(c);
        }
        const best = new Map();
        for (let k = start; k < end; k++) {
            const r = cells[k][1], c = m + cells[k][2];
            const root = rootOf(r);
            const seen = best.has(root) ? best.get(root) : 0;
            best.set(root, Math.max(seen, lastRank[r], lastRank[c]));
        }
        for (let k = start; k < end; k++) {
            const r = cells[k][1], c = cells[k][2];
            const value = best.get(rootOf(r)) + 1;
            answer[r][c] = value;
            lastRank[r] = value;
            lastRank[m + c] = value;
        }
        for (let k = start; k < end; k++) {
            parent[cells[k][1]] = cells[k][1];
            parent[m + cells[k][2]] = m + cells[k][2];
        }
        start = end;
    }
    return answer;
}
