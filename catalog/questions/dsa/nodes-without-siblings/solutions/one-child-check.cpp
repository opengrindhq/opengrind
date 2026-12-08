#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nodesWithoutSiblings(TreeNode* root) {
        vector<int> result;
        vector<TreeNode*> stack;
        if (root != nullptr) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->left != nullptr && node->right == nullptr) result.push_back(node->left->val);
            if (node->right != nullptr && node->left == nullptr) result.push_back(node->right->val);
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        return result;
    }
};
