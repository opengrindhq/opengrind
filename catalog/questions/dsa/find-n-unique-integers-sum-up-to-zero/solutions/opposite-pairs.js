/**
 * @param {number} n
 * @return {number[]}
 */
function sumZero(n) {
    const values = [];
    for (let k = 1; k <= Math.floor(n / 2); k++) {
        values.push(k, -k);
    }
    // An odd n leaves one place. Zero adds nothing to the total, and no pair contains it.
    if (n % 2 === 1) {
        values.push(0);
    }
    return values;
}
