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

    // Balls priced above t: every ball of the colours with more than t, minus the t cheapest of each.
    const ballsAbove = (t) => {
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] <= t) lo = mid + 1;
            else hi = mid;
        }
        const i = lo;  // the first colour with more than t balls
        const whole = suffix[i];
        const cheap = t * (m - i);
        const over = whole - cheap;
        return over;
    };

    let lo = 0, hi = values[m - 1];
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const above = ballsAbove(mid);
        if (above <= orders) hi = mid;
        else lo = mid + 1;
    }
    const threshold = lo;

    let total = 0n, sold = 0;
    for (const v of values) {
        if (v > threshold) {
            const first = threshold + 1;  // this colour sells the prices first through v
            const count = v - threshold;
            const series = (BigInt(first + v) * BigInt(count)) / 2n;
            total += series;
            sold += count;
        }
    }
    const rest = orders - sold;
    total += BigInt(rest) * BigInt(threshold);  // the rest sell at the threshold price
    return Number(total % 1000000007n);
}
