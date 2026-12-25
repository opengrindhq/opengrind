/**
 * @param {number[]} arr
 * @param {number[][]} queries
 * @return {number[]}
 */
function xorQueries(arr, queries) {
    // prefix[i] is the XOR of the values before position i.
    const prefix = new Array(arr.length + 1).fill(0);
    for (let i = 0; i < arr.length; i++) {
        const upToHere = prefix[i] ^ arr[i];
        prefix[i + 1] = upToHere;
    }
    const answers = [];
    for (const [left, right] of queries) {
        const upToRight = prefix[right + 1];
        const beforeLeft = prefix[left];
        answers.push(upToRight ^ beforeLeft);
    }
    return answers;
}
