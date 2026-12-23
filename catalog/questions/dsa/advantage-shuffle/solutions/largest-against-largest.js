/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number[]}
 */
function advantageCount(nums1, nums2) {
    const n = nums1.length;
    const ranked = [...nums1].sort((x, y) => x - y);
    // Positions from the strongest opponent down.
    const order = Array.from({ length: n }, (_, i) => i).sort((x, y) => nums2[y] - nums2[x]);
    const answer = new Array(n).fill(0);
    let lo = 0, hi = n - 1;
    for (const i of order) {
        if (ranked[hi] > nums2[i]) {
            answer[i] = ranked[hi--];
        } else {
            // Nothing left can beat this opponent, so spend the weakest number here.
            answer[i] = ranked[lo++];
        }
    }
    return answer;
}
