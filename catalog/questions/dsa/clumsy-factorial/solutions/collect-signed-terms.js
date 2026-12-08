/**
 * @param {number} n
 * @return {number}
 */
function clumsy(n) {
    let total = 0, current = n, sign = 1;
    for (let step = 0; step < n - 1; step++) {
        const k = n - 1 - step;
        const op = step % 4;
        if (op === 0) {
            current *= k;
        } else if (op === 1) {
            current = Math.floor(current / k);
        } else if (op === 2) {
            total += sign * current;
            current = k;
            sign = 1;
        } else {
            total += sign * current;
            current = k;
            sign = -1;
        }
    }
    return total + sign * current;
}
