/**
 * @param {number[]} arr
 * @return {number[]}
 */
function pairwiseXorTransform(arr) {
    const n = arr.length;
    const out = new Array(n);
    for (let i = 0; i < n - 1; i++) {
        out[i] = arr[i] ^ arr[i + 1];
    }
    out[n - 1] = arr[n - 1];
    return out;
}
