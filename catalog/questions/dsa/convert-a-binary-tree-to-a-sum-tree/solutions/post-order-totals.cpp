class Solution {
public:
    TreeNode* toSumTree(TreeNode* root) {
        convert(root);
        return root;
    }

private:
    // Returns the total of this subtree's original values.
    int convert(TreeNode* node) {
        if (!node) return 0;
        int original = node->val;
        int left = convert(node->left);
        int right = convert(node->right);
        int newValue = left + right;
        int total = original + left + right;
        node->val = newValue;
        return total;
    }
};
