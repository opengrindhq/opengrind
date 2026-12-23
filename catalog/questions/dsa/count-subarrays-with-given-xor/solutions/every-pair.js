/**
 * @param {number[]} arr
 * @param {number} target
 * @return {number}
 */
function countSubarraysWithXor(arr, target) {
    let total = 0;
    const n = arr.length;
    for (let start = 0; start < n; start++) {
        let acc = 0;
        for (let end = start; end < n; end++) {
            acc ^= arr[end]; // the XOR of the subarray from start to end
            if (acc === target) total++;
        }
    }
    return total;
}
