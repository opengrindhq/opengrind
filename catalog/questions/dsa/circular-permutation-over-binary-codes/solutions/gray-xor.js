/**
 * @param {number} n
 * @param {number} start
 * @return {number[]}
 */
function circularPermutation(n, start) {
    const res = [];
    for (let i = 0; i < (1 << n); i++) {
        res.push(start ^ (i ^ (i >> 1)));
    }
    return res;
}
