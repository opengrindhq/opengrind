/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function smallestXorSum(nums1, nums2) {
    const n = nums1.length;
    const used = new Array(n).fill(false);
    const order = new Array(n).fill(0);     // order[i]: the nums2 value paired with nums1[i]
    const added = new Array(n).fill(0);     // added[i]: the XOR of that pair
    const sums = new Array(n + 1).fill(0);  // sums[i]: the total of the first i pairs
    let best = Number.MAX_SAFE_INTEGER;

    function place(i) {
        if (i === n) {
            const total = sums[n];
            const least = Math.min(best, total);
            best = least;
            return;
        }
        for (let j = 0; j < n; j++) {
            if (!used[j]) {
                used[j] = true;
                order[i] = nums2[j];
                added[i] = nums1[i] ^ nums2[j];
                sums[i + 1] = sums[i] + added[i];
                place(i + 1);
                used[j] = false;
            }
        }
    }

    place(0);
    return best;
}
