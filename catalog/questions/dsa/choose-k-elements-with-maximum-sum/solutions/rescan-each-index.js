/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number} k
 * @return {number[]}
 */
function findMaxSum(nums1, nums2, k) {
    const answer = [];
    for (let i = 0; i < nums1.length; i++) {
        const limit = nums1[i];
        // Only a strictly smaller nums1 value counts, so position i and its ties stay out.
        const smaller = nums2.filter((_, j) => nums1[j] < limit).sort((a, b) => b - a);
        const taken = Math.min(k, smaller.length);
        let total = 0;
        for (let t = 0; t < taken; t++) total += smaller[t];
        answer.push(total);
    }
    return answer;
}
