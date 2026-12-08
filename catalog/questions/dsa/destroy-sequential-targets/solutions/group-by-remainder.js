/**
 * @param {number[]} nums
 * @param {number} space
 * @return {number}
 */
function destroyTargets(nums, space) {
    // Targets reached by one seed all leave the same remainder when divided by the step size.
    const size = new Map();
    for (const v of nums) {
        const r = v % space;
        size.set(r, (size.get(r) || 0) + 1);
    }
    let largest = 0;
    for (const count of size.values()) largest = Math.max(largest, count);
    // Only the smallest target in a largest group reaches the whole group.
    let answer = -1;
    for (const v of nums) {
        if (size.get(v % space) === largest && (answer === -1 || v < answer)) answer = v;
    }
    return answer;
}
