#include <vector>

class Solution {
public:
    TreeNode* searchBST(TreeNode* root, int val) {
        std::vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (!node) continue;
            int value = node->val;
            if (value == val) return node;
            stack.push_back(node->left);
            stack.push_back(node->right);
        }
        return nullptr;
    }
};
