/**
 * @param {number} n
 * @return {number}
 */
function pivotInteger(n) {
    const grandTotal = n * (n + 1) / 2;
    let left = 0;
    for (let x = 1; x <= n; x++) {
        left += x;
        const right = grandTotal - left + x;
        if (left === right) {
            return x;
        }
    }
    return -1;
}
