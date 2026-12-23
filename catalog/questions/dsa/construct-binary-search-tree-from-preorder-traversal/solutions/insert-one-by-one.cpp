#include <vector>

class Solution {
public:
    TreeNode* bstFromPreorder(std::vector<int>& preorder) {
        TreeNode* root = nullptr;
        for (int value : preorder) {
            root = insert(root, value);
        }
        return root;
    }

    TreeNode* insert(TreeNode* node, int value) {
        if (node == nullptr) {
            return new TreeNode(value);
        }
        if (value < node->val) {
            node->left = insert(node->left, value);
        } else {
            node->right = insert(node->right, value);
        }
        return node;
    }
};
