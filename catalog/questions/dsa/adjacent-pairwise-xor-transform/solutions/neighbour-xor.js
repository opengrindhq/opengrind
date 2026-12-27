/**
 * @param {number[]} arr
 * @return {number[]}
 */
function pairwiseXorTransform(arr) {
    const n = arr.length;
    const out = new Array(n);
    for (let i = 0; i < n - 1; i++) {
        const j = i + 1;
        const value = arr[i] ^ arr[j];
        out[i] = value;
    }
    out[n - 1] = arr[n - 1];
    return out;
}
