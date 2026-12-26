/**
 * @param {number} n
 * @param {number} x
 * @return {number}
 */
function minEnd(n, x) {
    let remaining = n - 1;
    let result = x;
    for (let bit = 0; remaining > 0; bit++) {
        if (Math.floor(x / 2 ** bit) % 2 === 0) {
            const digit = remaining % 2;
            if (digit === 1) result += 2 ** bit;
            remaining = Math.floor(remaining / 2);
        }
    }
    return result;
}
