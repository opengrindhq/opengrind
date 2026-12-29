function insertIntoMaxTree(root, val) {
    const nums = [];

    // Left side, then the node, then right side: the order the values had in the list.
    function read(cur) {
        if (cur === null) return;
        read(cur.left);
        nums.push(cur.val);
        read(cur.right);
    }

    // Build the tree of the piece nums[lo], ..., nums[hi - 1].
    function build(lo, hi) {
        const size = hi - lo;
        if (size === 0) return null;
        let top = lo;
        for (let i = lo + 1; i < hi; i++) {
            if (nums[i] > nums[top]) top = i;
        }
        const largest = nums[top];
        const node = new TreeNode(largest, null, null);
        node.left = build(lo, top);
        node.right = build(top + 1, hi);
        return node;
    }

    read(root);
    nums.push(val);
    return build(0, nums.length);
}
