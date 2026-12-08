/**
 * @param {number[]} arr
 * @return {number}
 */
function maxCircularSum(arr) {
    const values = [...arr].sort((a, b) => a - b);
    const n = values.length;
    const order = new Array(n);
    let lo = 0, hi = n - 1;
    for (let i = 0; i < n; i++) {
        order[i] = (i % 2 === 0) ? values[lo++] : values[hi--];
    }
    let total = 0;
    for (let i = 0; i < n; i++) {
        total += Math.abs(order[i] - order[(i + 1) % n]);
    }
    return total;
}
