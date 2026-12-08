/**
 * @param {number[]} arr
 * @param {number} m
 * @return {number}
 */
function maxProfit(arr, m) {
    const countAtLeast = (t) => {
        let c = 0;
        for (const a of arr) if (a >= t) c += a - t + 1;
        return c;
    };
    let lo = 1;
    let hi = arr.reduce((x, y) => Math.max(x, y), 0);
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        if (countAtLeast(mid) >= m) lo = mid; else hi = mid - 1;
    }
    const t = lo;
    let total = 0, taken = 0;
    for (const a of arr) {
        if (a > t) {
            const s = t + 1 + a, d = a - t;
            total += s % 2 === 0 ? (s / 2) * d : s * (d / 2);
            taken += d;
        }
    }
    return total + (m - taken) * t;
}
