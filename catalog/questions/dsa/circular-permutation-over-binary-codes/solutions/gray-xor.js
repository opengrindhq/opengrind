/**
 * @param {number} n
 * @param {number} start
 * @return {number[]}
 */
function circularPermutation(n, start) {
    const res = [];
    for (let i = 0; i < (1 << n); i++) {
        const half = i >> 1;
        const code = i ^ half;
        const value = start ^ code;
        res.push(value);
    }
    return res;
}
