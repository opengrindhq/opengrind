/**
 * @param {number[][]} coordinates
 * @param {number} k
 * @return {number}
 */
function maxPathLength(coordinates, k) {
    const n = coordinates.length;
    const order = [...Array(n).keys()].sort((p, q) => coordinates[p][0] - coordinates[q][0]);
    // before[end]: the most points in a path that ends at point end.
    const before = new Array(n).fill(0);
    for (let a = 0; a < n; a++) {
        const end = order[a];
        let lead = 0;  // the longest path ending lower left of it
        for (let b = 0; b < a; b++) {
            const q = order[b];
            if (coordinates[q][0] < coordinates[end][0] && coordinates[q][1] < coordinates[end][1]) {
                lead = Math.max(lead, before[q]);
            }
        }
        before[end] = lead + 1;
    }
    // after[start]: the most points in a path that starts at point start.
    const after = new Array(n).fill(0);
    for (let a = n - 1; a >= 0; a--) {
        const start = order[a];
        let tail = 0;  // the longest path starting upper right of it
        for (let b = a + 1; b < n; b++) {
            const q = order[b];
            if (coordinates[q][0] > coordinates[start][0] && coordinates[q][1] > coordinates[start][1]) {
                tail = Math.max(tail, after[q]);
            }
        }
        after[start] = tail + 1;
    }
    return before[k] + after[k] - 1;
}
