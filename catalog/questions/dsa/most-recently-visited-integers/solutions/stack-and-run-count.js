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
            const place = seen.length - dashes;  // where the answer sits in seen, if it exists
            const answer = place >= 0 ? seen[place] : -1;
            ans.push(answer);
        } else {
            seen.push(x);
            dashes = 0;
        }
    }
    return ans;
}
