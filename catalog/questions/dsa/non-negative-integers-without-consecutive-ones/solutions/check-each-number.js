/**
 * @param {number} n
 * @return {number}
 */
function findIntegers(n) {
    let count = 0;
    for (let x = 0; x <= n; x++) {
        const shifted = x >> 1;
        const clash = x & shifted; // a 1 here means x has two 1s side by side
        if (clash === 0) count++;
    }
    return count;
}
