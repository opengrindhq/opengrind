/**
 * @param {number[]} nums
 * @param {number[]} removeQueries
 * @return {number[]}
 */
function maximumSegmentSum(nums, removeQueries) {
    const n = nums.length;
    const removed = new Array(n).fill(false);
    const sums = new Array(n).fill(0);  // the running sum at each position
    const answer = [];
    for (const index of removeQueries) {
        removed[index] = true;
        let best = 0, run = 0;
        for (let k = 0; k < n; k++) {
            if (removed[k]) {
                run = 0;  // a gap ends the segment
            } else {
                run += nums[k];
            }
            sums[k] = run;
            best = Math.max(best, run);
        }
        answer.push(best);
    }
    return answer;
}
