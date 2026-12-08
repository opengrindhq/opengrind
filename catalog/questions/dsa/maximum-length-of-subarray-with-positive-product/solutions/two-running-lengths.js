/**
 * @param {number[]} nums
 * @return {number}
 */
function getMaxLen(nums) {
    let pos = 0, neg = 0, best = 0;
    for (const x of nums) {
        if (x === 0) {
            pos = 0;
            neg = 0;
        } else if (x > 0) {
            pos = pos + 1;
            neg = neg > 0 ? neg + 1 : 0;
        } else {
            const newPos = neg > 0 ? neg + 1 : 0;
            neg = pos + 1;
            pos = newPos;
        }
        best = Math.max(best, pos);
    }
    return best;
}
