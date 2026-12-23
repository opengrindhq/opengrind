/**
 * @param {number[][]} matrix
 * @return {number[][]}
 */
function allPairsDistances(matrix) {
    const INF = 1000000000;
    const n = matrix.length;
    const dist = Array.from({length: n}, (_, i) =>
        Array.from({length: n}, (_, j) => (i === j ? 0 : matrix[i][j] === -1 ? INF : matrix[i][j])));
    // Let each town take a turn as a stop; after its turn, every entry is the best trip using only the towns so far as stops.
    for (let k = 0; k < n; k++) {
        for (let i = 0; i < n; i++) {
            if (dist[i][k] === INF) continue;
            for (let j = 0; j < n; j++) {
                const through = dist[i][k] + dist[k][j];
                if (through < dist[i][j]) {
                    dist[i][j] = through;
                }
            }
        }
    }
    return dist.map((row) => row.map((d) => (d === INF ? -1 : d)));
}
