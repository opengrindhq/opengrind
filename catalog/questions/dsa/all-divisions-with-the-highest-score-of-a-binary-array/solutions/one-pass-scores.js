/**
 * @param {number[]} nums
 * @return {number[]}
 */
function maxScoreIndices(nums) {
    const n = nums.length;
    let onesRight = 0; // ones in the right part; every element starts there
    for (const v of nums) onesRight += v;
    let zerosLeft = 0; // zeros in the left part, which starts empty
    let best = -1;
    const splits = [];
    for (let i = 0; i <= n; i++) {
        const score = zerosLeft + onesRight;
        if (score > best) {
            best = score;
            splits.length = 0;
            splits.push(i);
        } else if (score === best) {
            splits.push(i);
        }
        if (i < n) {
            if (nums[i] === 0) {
                zerosLeft++;
            } else {
                onesRight--;
            }
        }
    }
    return splits;
}
