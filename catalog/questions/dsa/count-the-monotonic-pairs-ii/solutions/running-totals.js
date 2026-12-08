/**
 * @param {number[]} nums
 * @return {number}
 */
function countOfPairs(nums) {
    const MOD = 1000000007;
    // ways[v] counts the arrays so far whose first array is v at the current position.
    let ways = new Array(nums[0] + 1).fill(1);
    for (let i = 1; i < nums.length; i++) {
        // The second array can only fall, so the first array rises by at least the rise in nums.
        const step = Math.max(0, nums[i] - nums[i - 1]);
        const totals = new Array(ways.length);
        let running = 0;
        for (let v = 0; v < ways.length; v++) {
            running = (running + ways[v]) % MOD;
            totals[v] = running;
        }
        const next = new Array(nums[i] + 1).fill(0);
        for (let w = 0; w <= nums[i]; w++) {
            const top = Math.min(ways.length - 1, w - step);
            if (top >= 0) next[w] = totals[top];
        }
        ways = next;
    }
    let answer = 0;
    for (const count of ways) {
        answer = (answer + count) % MOD;
    }
    return answer;
}
