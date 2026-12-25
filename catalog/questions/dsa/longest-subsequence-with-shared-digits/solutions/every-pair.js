/**
 * @param {number[]} nums
 * @return {number}
 */
function longestSharedDigits(nums) {
    const n = nums.length;
    // Each set of digits is one integer: bit d is on when the number contains the digit d.
    const digitSets = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        for (const c of String(nums[i])) {
            digitSets[i] |= 1 << Number(c);
        }
    }
    // best[i]: the longest chain that ends at nums[i]. Alone, a number is a chain of 1.
    const best = new Array(n).fill(1);
    let answer = 1;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < i; j++) {
            const shared = digitSets[i] & digitSets[j];
            if (shared !== 0 && best[j] + 1 > best[i]) {
                best[i] = best[j] + 1;
            }
        }
        answer = Math.max(answer, best[i]);
    }
    return answer;
}
