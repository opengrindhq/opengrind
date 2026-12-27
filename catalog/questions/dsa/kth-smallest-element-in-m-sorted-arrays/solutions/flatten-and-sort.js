/**
 * @param {number[][]} arrays
 * @param {number} k
 * @return {number}
 */
function kthSmallest(arrays, k) {
    const values = [];
    for (const arr of arrays) {
        for (const v of arr) values.push(v);
    }
    values.sort((a, b) => a - b);
    // k counts from 1, and positions count from 0.
    const position = k - 1;
    return values[position];
}
