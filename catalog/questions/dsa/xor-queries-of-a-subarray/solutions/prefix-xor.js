/**
 * @param {number[]} arr
 * @param {number[][]} queries
 * @return {number[]}
 */
function xorQueries(arr, queries) {
    // prefix[i] is the XOR of the values before position i.
    const prefix = new Array(arr.length + 1).fill(0);
    for (let i = 0; i < arr.length; i++) {
        prefix[i + 1] = prefix[i] ^ arr[i];
    }
    return queries.map(([left, right]) => prefix[right + 1] ^ prefix[left]);
}
