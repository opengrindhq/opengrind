/**
 * @param {number[]} nums
 * @return {number}
 */
function longestSharedDigits(nums) {
    const bestEnding = new Array(10).fill(0);
    let answer = 0;
    for (const x of nums) {
        const digits = String(x);
        let length = 1;
        for (const c of digits) {
            length = Math.max(length, 1 + bestEnding[Number(c)]);
        }
        for (const c of digits) {
            bestEnding[Number(c)] = Math.max(bestEnding[Number(c)], length);
        }
        answer = Math.max(answer, length);
    }
    return answer;
}
