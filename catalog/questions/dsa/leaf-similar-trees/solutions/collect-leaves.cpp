#include <vector>
using namespace std;

class Solution {
public:
    bool leafSimilar(TreeNode* root1, TreeNode* root2) {
        return leafValues(root1) == leafValues(root2);
    }

private:
    // Leaves from left to right, using an explicit stack (right child pushed first).
    vector<int> leafValues(TreeNode* root) {
        vector<int> leaves;
        vector<TreeNode*> stack;
        if (root != nullptr) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->left == nullptr && node->right == nullptr) {
                leaves.push_back(node->val);
                continue;
            }
            if (node->right != nullptr) stack.push_back(node->right);
            if (node->left != nullptr) stack.push_back(node->left);
        }
        return leaves;
    }
};
