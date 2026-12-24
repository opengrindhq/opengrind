function constructMaximumBinaryTree(nums) {
    // Each job is a slice of nums, plus the node and side it hangs from. An explicit list of jobs
    // keeps a 1000-deep tree from overflowing the call stack.
    let root = null;
    const jobs = [[0, nums.length, null, ""]];
    while (jobs.length > 0) {
        const [lo, hi, parent, side] = jobs.pop();
        const size = hi - lo;
        if (size === 0) continue;
        let top = lo;
        for (let i = lo + 1; i < hi; i++) {
            if (nums[i] > nums[top]) top = i;
        }
        const node = new TreeNode(nums[top], null, null);
        if (parent === null) {
            root = node;
        } else if (side === "left") {
            parent.left = node;
        } else {
            parent.right = node;
        }
        jobs.push([lo, top, node, "left"]);
        jobs.push([top + 1, hi, node, "right"]);
    }
    return root;
}
