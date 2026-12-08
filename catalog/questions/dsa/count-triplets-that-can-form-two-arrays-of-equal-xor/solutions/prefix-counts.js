/**
 * @param {number[]} arr
 * @return {number}
 */
function countTriplets(arr) {
    const n = arr.length;
    // prefix[m] is the XOR of the first m values. Two segments have equal XOR
    // exactly when prefix[i] == prefix[k + 1].
    const prefix = new Array(n + 1).fill(0);
    for (let m = 0; m < n; m++) prefix[m + 1] = prefix[m] ^ arr[m];
    const count = new Map();     // how many positions so far have each prefix value
    const indexSum = new Map();  // the sum of those positions
    let answer = 0;
    for (let m = 0; m <= n; m++) {
        const v = prefix[m];
        if (count.has(v)) {
            // Each earlier position i with this value pairs with m; j can be any of the m - i - 1 positions between.
            answer += count.get(v) * (m - 1) - indexSum.get(v);
        }
        count.set(v, (count.get(v) || 0) + 1);
        indexSum.set(v, (indexSum.get(v) || 0) + m);
    }
    return answer;
}
