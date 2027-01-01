/**
 * @param {number} n
 * @return {number}
 */
function countDistinctDigitNumbers(n) {
    let count = 0;
    for (let x = 1; x <= n; x++) {
        const text = String(x);
        const distinct = new Set(text).size === text.length;
        if (distinct) count++;
    }
    return count;
}
