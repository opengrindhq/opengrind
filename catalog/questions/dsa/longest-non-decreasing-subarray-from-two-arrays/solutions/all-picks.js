/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxNonDecreasingLength(nums1, nums2) {
    const n = nums1.length;
    let best = 0;
    const picks = new Array(n).fill(0); // 0 takes nums1[i], 1 takes nums2[i]
    while (true) {
        const values = picks.map((pick, i) => (pick ? nums2[i] : nums1[i]));
        let longest = 1, run = 1;
        for (let i = 1; i < n; i++) {
            run = values[i - 1] <= values[i] ? run + 1 : 1;
            longest = Math.max(longest, run);
        }
        best = Math.max(best, longest);

        // Count up in binary to get the next set of picks.
        let at = n - 1;
        while (at >= 0 && picks[at] === 1) picks[at--] = 0;
        if (at < 0) return best;
        picks[at] = 1;
    }
}
