/**
 * @param {number[]} positions
 * @param {number} k
 * @return {number}
 */
function minRadius(positions, k) {
    const pts = [...positions].sort((a, b) => a - b);
    const n = pts.length;
    const bombsNeeded = (r) => {
        let count = 0, i = 0;
        while (i < n) {
            count++;
            const reach = pts[i] + 2 * r;
            while (i < n && pts[i] <= reach) i++;
        }
        return count;
    };
    let lo = 0, hi = pts[n - 1] - pts[0];
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (bombsNeeded(mid) <= k) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
