/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function findKOr(nums, k) {
    const n = nums.length;
    const group = [];  // k positions, left to right
    for (let j = 0; j < k; j++) group.push(j);
    let result = 0;
    while (true) {
        let common = nums[group[0]];
        for (const i of group) {
            common &= nums[i];  // keeps only the bits every member has
        }
        result |= common;
        // Move on to the next group: step the last position that still has room.
        let j = k - 1;
        while (j >= 0 && group[j] === n - k + j) j--;
        if (j < 0) return result;
        group[j]++;
        for (let m = j + 1; m < k; m++) group[m] = group[m - 1] + 1;
    }
}
