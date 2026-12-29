#include <vector>
using namespace std;

class Solution {
public:
    bool isDeadEnd(TreeNode* root) {
        vector<int> leaves;
        vector<TreeNode*> stack;
        if (root != nullptr) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->left == nullptr && node->right == nullptr) leaves.push_back(node->val);
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        for (int v : leaves) {
            int below = v - 1;
            int above = v + 1;
            // Positive values start at 1, so a leaf of 1 has nothing on its left.
            bool leftFull = v == 1;
            bool rightFull = false;
            // Walk the whole tree again, looking for the two neighbouring values.
            stack.push_back(root);
            while (!stack.empty()) {
                TreeNode* node = stack.back();
                stack.pop_back();
                if (node->val == below) leftFull = true;
                if (node->val == above) rightFull = true;
                if (node->left != nullptr) stack.push_back(node->left);
                if (node->right != nullptr) stack.push_back(node->right);
            }
            if (leftFull && rightFull) return true;
        }
        return false;
    }
};
