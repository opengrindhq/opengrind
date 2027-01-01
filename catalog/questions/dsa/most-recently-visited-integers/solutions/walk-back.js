/**
 * @param {number[]} nums
 * @return {number[]}
 */
function lastVisitedIntegers(nums) {
    const ans = [];
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] !== -1) {
            continue;
        }
        let start = i;  // where this run of -1s begins
        while (start > 0 && nums[start - 1] === -1) {
            start--;
        }
        const k = i - start + 1;

        let found = 0;  // positives met on the way back
        let j = start;
        while (j > 0 && found < k) {
            j--;
            if (nums[j] !== -1) {
                found++;
            }
        }
        const answer = found === k ? nums[j] : -1;
        ans.push(answer);
    }
    return ans;
}
