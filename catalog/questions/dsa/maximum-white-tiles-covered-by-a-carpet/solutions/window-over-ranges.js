/**
 * @param {number[][]} tiles
 * @param {number} carpetLen
 * @return {number}
 */
function maximumWhiteTiles(tiles, carpetLen) {
    const sorted = [...tiles].sort((a, b) => a[0] - b[0]);
    const n = sorted.length;
    const whole = new Array(n + 1).fill(0);
    for (let k = 0; k < n; k++) {
        whole[k + 1] = whole[k] + sorted[k][1] - sorted[k][0] + 1;
    }
    let best = 0;
    let reach = 0;
    for (let i = 0; i < n; i++) {
        const start = sorted[i][0];
        const end = start + carpetLen - 1;
        reach = Math.max(reach, i);
        while (reach < n && sorted[reach][1] <= end) reach++;
        const full = whole[reach] - whole[i]; // white tiles in the ranges covered from end to end
        let part = 0; // white tiles reached in the next range
        if (reach < n && sorted[reach][0] <= end) part = end - sorted[reach][0] + 1;
        const covered = full + part;
        best = Math.max(best, covered);
    }
    return best;
}
