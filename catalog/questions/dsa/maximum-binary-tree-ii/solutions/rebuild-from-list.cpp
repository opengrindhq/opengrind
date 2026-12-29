class Solution {
    vector<int> nums;

    // Left side, then the node, then right side: the order the values had in the list.
    void read(TreeNode* cur) {
        if (cur == nullptr) return;
        read(cur->left);
        nums.push_back(cur->val);
        read(cur->right);
    }

    // Build the tree of the piece nums[lo], ..., nums[hi - 1].
    TreeNode* build(int lo, int hi) {
        int size = hi - lo;
        if (size == 0) return nullptr;
        int top = lo;
        for (int i = lo + 1; i < hi; i++) {
            if (nums[i] > nums[top]) top = i;
        }
        int largest = nums[top];
        TreeNode* node = new TreeNode(largest, nullptr, nullptr);
        node->left = build(lo, top);
        node->right = build(top + 1, hi);
        return node;
    }

public:
    TreeNode* insertIntoMaxTree(TreeNode* root, int val) {
        nums.clear();
        read(root);
        nums.push_back(val);
        return build(0, (int)nums.size());
    }
};
