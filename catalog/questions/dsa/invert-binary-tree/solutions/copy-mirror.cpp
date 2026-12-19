class Solution {
public:
    TreeNode* invertTree(TreeNode* root) {
        if (root == nullptr) {
            return nullptr;
        }
        // The copy's left side is the mirrored right side, and its right side the mirrored left side.
        TreeNode* left = invertTree(root->right);
        TreeNode* right = invertTree(root->left);
        return new TreeNode(root->val, left, right);
    }
};
