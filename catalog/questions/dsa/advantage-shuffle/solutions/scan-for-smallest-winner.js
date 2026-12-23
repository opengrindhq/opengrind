/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number[]}
 */
function advantageCount(nums1, nums2) {
    const n = nums2.length;
    const remaining = [...nums1].sort((x, y) => x - y);
    // Positions from the weakest opponent up.
    const order = Array.from({ length: n }, (_, i) => i).sort((x, y) => nums2[x] - nums2[y]);
    const answer = new Array(n).fill(0);
    for (const i of order) {
        // When no number left can win, the smallest is spent.
        let beat = 0;
        for (let j = 0; j < remaining.length; j++) {
            if (remaining[j] > nums2[i]) {
                beat = j;
                break;
            }
        }
        answer[i] = remaining[beat];
        remaining.splice(beat, 1);
    }
    return answer;
}
