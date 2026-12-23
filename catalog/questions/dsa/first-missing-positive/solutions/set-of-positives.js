/**
 * @param {number[]} nums
 * @return {number}
 */
function firstMissingPositive(nums) {
    const seen = new Set();
    for (const x of nums) {
        if (x > 0) {
            seen.add(x);
        }
    }
    // One of 1 to n + 1 is always missing, so this loop always returns.
    for (let answer = 1; ; answer++) {
        const found = seen.has(answer);
        if (!found) {
            return answer;
        }
    }
}
