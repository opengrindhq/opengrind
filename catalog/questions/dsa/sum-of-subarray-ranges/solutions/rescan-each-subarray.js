/**
 * @param {number[]} nums
 * @return {number}
 */
function subArrayRanges(nums) {
    const n = nums.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            const piece = nums.slice(start, end + 1);
            const gap = Math.max(...piece) - Math.min(...piece);
            total += gap;
        }
    }
    return total;
}
