/**
 * @param {number[]} arr
 * @return {number}
 */
function countTriplets(arr) {
    const n = arr.length;
    let total = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j; k < n; k++) {
                let a = 0;  // XOR of the first part, i to j - 1
                for (let t = i; t < j; t++) a ^= arr[t];
                let b = 0;  // XOR of the second part, j to k
                for (let t = j; t <= k; t++) b ^= arr[t];
                if (a === b) total++;
            }
        }
    }
    return total;
}
