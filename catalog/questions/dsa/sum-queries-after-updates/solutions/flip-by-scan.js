/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number[][]} queries
 * @return {number[]}
 */
function handleQuery(nums1, nums2, queries) {
    const bits = [...nums1];
    let ones = bits.reduce((sum, bit) => sum + bit, 0);
    let total = nums2.reduce((sum, x) => sum + x, 0);
    const answers = [];
    for (const [kind, a, b] of queries) {
        if (kind === 1) {
            for (let i = a; i <= b; i++) {
                if (bits[i]) {
                    ones--;
                } else {
                    ones++;
                }
                bits[i] ^= 1;
            }
        } else if (kind === 2) {
            const growth = a * ones;
            total += growth;
        } else {
            answers.push(total);
        }
    }
    return answers;
}
