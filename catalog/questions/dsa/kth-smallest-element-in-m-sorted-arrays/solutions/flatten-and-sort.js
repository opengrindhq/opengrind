/**
 * @param {number[][]} arrays
 * @param {number} k
 * @return {number}
 */
function kthSmallest(arrays, k) {
    const gathered = [];
    for (const arr of arrays) {
        for (const v of arr) gathered.push(v);
    }
    const values = gathered.slice().sort((a, b) => a - b);
    // k counts from 1, and positions count from 0.
    const position = k - 1;
    return values[position];
}
