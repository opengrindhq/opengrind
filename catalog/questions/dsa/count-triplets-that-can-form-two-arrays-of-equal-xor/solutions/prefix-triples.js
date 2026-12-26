/**
 * @param {number[]} arr
 * @return {number}
 */
function countTriplets(arr) {
    const n = arr.length;
    // prefix[m] is the XOR of the first m values, so any part's XOR is two of them XORed together.
    const prefix = new Array(n + 1).fill(0);
    for (let m = 0; m < n; m++) prefix[m + 1] = prefix[m] ^ arr[m];
    let total = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j; k < n; k++) {
                const end = k + 1;  // the cut after the second part
                const a = prefix[j] ^ prefix[i];
                const b = prefix[end] ^ prefix[j];
                if (a === b) total++;
            }
        }
    }
    return total;
}
