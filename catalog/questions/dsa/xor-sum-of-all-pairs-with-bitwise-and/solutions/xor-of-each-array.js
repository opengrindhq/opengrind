/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number}
 */
function xorSumOfAndPairs(arr1, arr2) {
    let first = 0, second = 0;
    for (const value of arr1) first ^= value;
    for (const value of arr2) second ^= value;
    return first & second;
}
