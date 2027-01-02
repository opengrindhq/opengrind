#include <vector>
using namespace std;

class Solution {
public:
    int countEqualSubtreeSums(TreeNode* root) {
        if (!root) return 0;
        int count = 0;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            long long left = sideSum(node->left);
            long long right = sideSum(node->right);
            bool passes = left == node->val && right == node->val;
            if (passes) count++;
            if (node->right) stack.push_back(node->right);
            if (node->left) stack.push_back(node->left);
        }
        return count;
    }

private:
    // Add up every value in one subtree, from scratch. An empty one sums to 0.
    long long sideSum(TreeNode* top) {
        long long total = 0;
        vector<TreeNode*> stack;
        if (top) stack.push_back(top);
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            total += node->val;
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        return total;
    }
};
