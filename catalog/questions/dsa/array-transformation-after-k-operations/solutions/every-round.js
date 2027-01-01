/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function transformAfterK(arr, k) {
    let values = arr.slice();
    for (let roundNo = 1; roundNo <= k; roundNo++) {
        let largest = values[0];
        for (const x of values) largest = Math.max(largest, x);
        values = values.map(x => largest - x);
    }
    return values;
}
