/**
 * @param {number[]} positions
 * @param {number} k
 * @return {number}
 */
function minRadius(positions, k) {
    const pts = [...positions].sort((a, b) => a - b);
    const n = pts.length;
    const placeBombs = (r) => {
        const bombs = [];
        let i = 0;
        while (i < n) {
            const bomb = pts[i] + r; // as far right as a bomb can go and still hit the leftmost enemy left
            bombs.push(bomb);
            const reach = bomb + r;
            while (i < n && pts[i] <= reach) i++;
        }
        return bombs;
    };
    let lo = 0, hi = pts[n - 1] - pts[0];
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const bombs = placeBombs(mid);
        if (bombs.length <= k) hi = mid; // mid works, so every bigger power does too; mid may still be the smallest
        else lo = mid + 1; // mid is too small, so every smaller power is too
    }
    return lo;
}
