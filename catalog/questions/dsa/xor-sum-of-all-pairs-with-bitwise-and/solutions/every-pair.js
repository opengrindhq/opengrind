/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number}
 */
function xorSumOfAndPairs(arr1, arr2) {
    let result = 0;
    for (const a of arr1) {
        for (const b of arr2) {
            const product = a & b;
            result ^= product;
        }
    }
    return result;
}
