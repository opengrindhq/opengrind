/**
 * @param {number[]} obstacles
 * @return {number[]}
 */
function longestObstacleCourseAtEachPosition(obstacles) {
    // tails[L]: the smallest height that ends a course of length L + 1 seen so far.
    const tails = [];
    const answer = [];
    for (const h of obstacles) {
        let lo = 0, hi = tails.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (tails[mid] <= h) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        if (lo === tails.length) {
            tails.push(h);
        } else {
            tails[lo] = h;
        }
        answer.push(lo + 1);
    }
    return answer;
}
