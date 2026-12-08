#include <vector>
using namespace std;

class Solution {
public:
    int rangeSumBST(TreeNode* root, int low, int high) {
        int total = 0;
        vector<TreeNode*> stack;
        if (root) stack.push_back(root);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (low <= node->val && node->val <= high) total += node->val;
            if (node->val > low && node->left) stack.push_back(node->left);
            if (node->val < high && node->right) stack.push_back(node->right);
        }
        return total;
    }
};
