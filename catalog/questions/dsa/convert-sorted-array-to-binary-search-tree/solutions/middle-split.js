/**
 * @param {number[]} nums
 * @return {TreeNode}
 */
function sortedArrayToBst(nums) {
    function build(lo, hi) {
        if (lo > hi) {
            return null;
        }
        const mid = Math.floor((lo + hi) / 2);
        return new TreeNode(nums[mid], build(lo, mid - 1), build(mid + 1, hi));
    }
    return build(0, nums.length - 1);
}
