/**
 * @param {number[]} obstacles
 * @return {number[]}
 */
function longestObstacleCourseAtEachPosition(obstacles) {
    // tails[k]: the lowest height that can end a course of length k + 1.
    const tails = [];
    const answer = [];
    for (const h of obstacles) {
        // pos: the first kept height taller than h. Heights equal to h are passed: h can follow them.
        let lo = 0, hi = tails.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (tails[mid] <= h) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        const pos = lo;
        if (pos === tails.length) {
            tails.push(h);
        } else {
            tails[pos] = h;
        }
        answer.push(pos + 1);
    }
    return answer;
}
