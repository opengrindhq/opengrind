/**
 * @param {number[]} inventory
 * @param {number} orders
 * @return {number}
 */
function maxProfit(inventory, orders) {
    const values = [...inventory].sort((a, b) => a - b);
    const m = values.length;
    const suffix = new Array(m + 1).fill(0);  // suffix[i] is the sum of values[i:]
    for (let i = m - 1; i >= 0; i--) suffix[i] = suffix[i + 1] + values[i];

    // Balls priced above t: each colour with more than t balls contributes its count above t.
    const ballsAbove = (t) => {
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] <= t) lo = mid + 1;
            else hi = mid;
        }
        return suffix[lo] - t * (m - lo);
    };

    let lo = 0, hi = values[m - 1];
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (ballsAbove(mid) <= orders) hi = mid;
        else lo = mid + 1;
    }
    const threshold = lo;

    let total = 0n, sold = 0;
    for (const v of values) {
        if (v > threshold) {
            const count = v - threshold;
            total += (BigInt(v + threshold + 1) * BigInt(count)) / 2n;
            sold += count;
        }
    }
    total += BigInt(orders - sold) * BigInt(threshold);
    return Number(total % 1000000007n);
}
