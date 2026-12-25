/**
 * @param {number[]} arr
 * @return {number}
 */
function countTriplets(arr) {
    const n = arr.length;
    // prefix[m] is the XOR of the first m values, the running XOR at cut m.
    // Two parts have equal XOR exactly when prefix[i] === prefix[k + 1].
    const prefix = new Array(n + 1).fill(0);
    for (let m = 0; m < n; m++) prefix[m + 1] = prefix[m] ^ arr[m];
    const count = new Map();     // how many cuts so far have each running XOR
    const indexSum = new Map();  // the sum of those cuts
    let answer = 0;
    for (let m = 0; m <= n; m++) {
        const v = prefix[m];
        const starts = count.get(v) || 0;
        const startSum = indexSum.get(v) || 0;
        // A start at cut i leaves the middle cuts i + 1 to m - 1, which is last - i of them.
        const last = m - 1;
        const added = starts * last - startSum;
        answer += added;
        count.set(v, starts + 1);
        indexSum.set(v, startSum + m);
    }
    return answer;
}
