class Solution {
public:
    void flatten(TreeNode* root) {
        TreeNode* node = root;
        while (node != nullptr) {
            if (node->left != nullptr) {
                TreeNode* rightmost = node->left;
                while (rightmost->right != nullptr) rightmost = rightmost->right;
                rightmost->right = node->right;
                node->right = node->left;
                node->left = nullptr;
            }
            node = node->right;
        }
    }
};
