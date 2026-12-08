/**
 * @param {number[]} nums
 * @return {number[]}
 */
function lastVisitedIntegers(nums) {
    const seen = [];  // positives in arrival order, so the newest is last
    const ans = [];
    let dashes = 0;  // -1s in the current run
    for (const x of nums) {
        if (x === -1) {
            dashes++;
            ans.push(dashes <= seen.length ? seen[seen.length - dashes] : -1);
        } else {
            seen.push(x);
            dashes = 0;
        }
    }
    return ans;
}
