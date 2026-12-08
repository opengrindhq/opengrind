/**
 * @param {number[][]} board
 * @return {number}
 */
function maximumValueSum(board) {
    const rows = board.length;
    // Each row keeps its three best cells as [value, column], best first.
    const top = board.map((row) => {
        const order = row.map((_, c) => c).sort((a, b) => row[b] - row[a]).slice(0, 3);
        return order.map((c) => [row[c], c]);
    });
    // Rows are sorted by their best cell, so the bound below only shrinks as the search goes on.
    top.sort((a, b) => b[0][0] - a[0][0]);
    let best = null;
    for (let i = 0; i + 2 < rows; i++) {
        if (best !== null && top[i][0][0] + top[i + 1][0][0] + top[i + 2][0][0] <= best) break;
        for (let j = i + 1; j + 1 < rows; j++) {
            if (best !== null && top[i][0][0] + top[j][0][0] + top[j + 1][0][0] <= best) break;
            for (let k = j + 1; k < rows; k++) {
                if (best !== null && top[i][0][0] + top[j][0][0] + top[k][0][0] <= best) break;
                for (const [va, ca] of top[i]) {
                    for (const [vb, cb] of top[j]) {
                        if (cb === ca) continue;
                        for (const [vc, cc] of top[k]) {
                            if (cc === ca || cc === cb) continue;
                            const total = va + vb + vc;
                            if (best === null || total > best) best = total;
                        }
                    }
                }
            }
        }
    }
    return best;
}
