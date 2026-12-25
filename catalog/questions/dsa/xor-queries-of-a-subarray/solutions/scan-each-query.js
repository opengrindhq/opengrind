/**
 * @param {number[]} arr
 * @param {number[][]} queries
 * @return {number[]}
 */
function xorQueries(arr, queries) {
    const answers = [];
    for (const [left, right] of queries) {
        let value = 0;
        for (let i = left; i <= right; i++) {
            value ^= arr[i];
        }
        answers.push(value);
    }
    return answers;
}
