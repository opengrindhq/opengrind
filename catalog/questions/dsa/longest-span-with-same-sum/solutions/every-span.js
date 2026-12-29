/**
 * @param {number[]} a1
 * @param {number[]} a2
 * @return {number}
 */
function longestSpan(a1, a2) {
    let best = 0;
    for (let start = 0; start < a1.length; start++) {
        let sum1 = 0, sum2 = 0;
        for (let end = start; end < a1.length; end++) {
            sum1 += a1[end];
            sum2 += a2[end];
            if (sum1 === sum2) {
                const length = end - start + 1;
                best = Math.max(best, length);
            }
        }
    }
    return best;
}
