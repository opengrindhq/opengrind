/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number[][]} queries
 * @return {number[]}
 */
function maximumSumQueries(nums1, nums2, queries) {
    const answer = [];
    for (const [x, y] of queries) {
        let best = -1;
        for (let j = 0; j < nums1.length; j++) {
            const a = nums1[j], b = nums2[j];
            if (a >= x && b >= y && a + b > best) {
                best = a + b;
            }
        }
        answer.push(best);
    }
    return answer;
}
