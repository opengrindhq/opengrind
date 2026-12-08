/**
 * @param {number[]} nums
 * @return {number}
 */
function uniqueXorTriplets(nums) {
    const n = nums.length;
    if (n <= 2) return n;
    return 2 ** n.toString(2).length;
}
