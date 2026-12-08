#include <vector>
using namespace std;

class Solution {
public:
    bool isFullBinaryTree(TreeNode* root) {
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if ((node->left == nullptr) != (node->right == nullptr)) return false;
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        return true;
    }
};
