/**
 * @param {number[]} nums
 * @return {TreeNode}
 */
function sortedArrayToBst(nums) {
    function build(lo, hi) {
        // Builds the tree for nums[lo..hi], both ends included.
        if (lo > hi) {
            return null;
        }
        const mid = Math.floor((lo + hi) / 2);
        const node = new TreeNode(nums[mid]);
        node.left = build(lo, mid - 1);
        node.right = build(mid + 1, hi);
        return node;
    }
    return build(0, nums.length - 1);
}
