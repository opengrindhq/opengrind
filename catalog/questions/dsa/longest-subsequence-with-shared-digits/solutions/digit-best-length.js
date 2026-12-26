/**
 * @param {number[]} nums
 * @return {number}
 */
function longestSharedDigits(nums) {
    // bestEnding[d]: the longest chain so far that ends in a number containing the digit d.
    const bestEnding = new Array(10).fill(0);
    let answer = 0;
    for (const x of nums) {
        const digits = String(x);
        // Read every slot of x before writing any, so x never follows itself.
        let before = 0;
        for (const c of digits) {
            before = Math.max(before, bestEnding[Number(c)]);
        }
        const length = before + 1;
        for (const c of digits) {
            bestEnding[Number(c)] = Math.max(bestEnding[Number(c)], length);
        }
        answer = Math.max(answer, length);
    }
    return answer;
}
