/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function transformAfterK(arr, k) {
    if (k === 0) return arr.slice();
    let largest = arr[0], smallest = arr[0];
    for (const x of arr) {
        largest = Math.max(largest, x);
        smallest = Math.min(smallest, x);
    }
    const result = [];
    for (const x of arr) {
        if (k % 2 === 1) result.push(largest - x);  // the same as after one round
        else result.push(x - smallest);             // the same as after two rounds
    }
    return result;
}
