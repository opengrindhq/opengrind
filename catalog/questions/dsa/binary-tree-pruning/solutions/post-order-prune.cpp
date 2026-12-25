class Solution {
public:
    TreeNode* pruneTree(TreeNode* root) {
        return prune(root);
    }

private:
    // Returns the node if it stays, otherwise nullptr. Both children are settled first.
    TreeNode* prune(TreeNode* node) {
        if (node == nullptr) return nullptr;
        node->left = prune(node->left);
        node->right = prune(node->right);
        bool keep = node->val == 1 || node->left != nullptr || node->right != nullptr;
        return keep ? node : nullptr;
    }
};
