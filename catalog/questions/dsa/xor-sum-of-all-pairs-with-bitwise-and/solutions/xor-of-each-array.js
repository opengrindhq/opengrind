/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number}
 */
function xorSumOfAndPairs(arr1, arr2) {
    let first = 0, second = 0;
    for (const a of arr1) first ^= a;
    for (const b of arr2) second ^= b;
    // A bit is left in a total when an odd number of its array has it. The answer needs both counts odd.
    const answer = first & second;
    return answer;
}
