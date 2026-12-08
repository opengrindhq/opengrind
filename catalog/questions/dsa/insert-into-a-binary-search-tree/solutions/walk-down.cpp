class Solution {
public:
    TreeNode* insertIntoBST(TreeNode* root, int val) {
        if (root == nullptr) return new TreeNode(val);
        TreeNode* node = root;
        while (true) {
            if (val < node->val) {
                if (node->left == nullptr) {
                    node->left = new TreeNode(val);
                    return root;
                }
                node = node->left;
            } else {
                if (node->right == nullptr) {
                    node->right = new TreeNode(val);
                    return root;
                }
                node = node->right;
            }
        }
    }
};
