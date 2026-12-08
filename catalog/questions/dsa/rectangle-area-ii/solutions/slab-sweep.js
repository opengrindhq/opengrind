/**
 * @param {number[][]} rectangles
 * @return {number}
 */
function rectangleArea(rectangles) {
    const MOD = 1000000007n;
    const xs = [...new Set(rectangles.flatMap((r) => [r[0], r[2]]))].sort((a, b) => a - b);
    let total = 0n;
    for (let i = 0; i + 1 < xs.length; i++) {
        const left = xs[i], right = xs[i + 1];
        const spans = rectangles
            .filter((r) => r[0] <= left && right <= r[2])
            .map((r) => [r[1], r[3]])
            .sort((a, b) => a[0] - b[0]);
        let covered = 0;
        let low = 0, high = 0;
        let active = false;
        for (const [y1, y2] of spans) {
            if (!active || y1 > high) {
                if (active) covered += high - low;
                low = y1;
                high = y2;
                active = true;
            } else {
                high = Math.max(high, y2);
            }
        }
        if (active) covered += high - low;
        total = (total + BigInt(right - left) * BigInt(covered)) % MOD;
    }
    return Number(total);
}
