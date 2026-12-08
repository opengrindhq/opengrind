/**
 * @param {number} n
 * @return {number[]}
 */
function sumZero(n) {
    const values = [];
    for (let k = 1; k <= Math.floor(n / 2); k++) {
        values.push(k, -k);
    }
    // An odd count needs a zero: it is its own value, so it adds nothing to the total.
    if (n % 2 === 1) {
        values.push(0);
    }
    return values;
}
