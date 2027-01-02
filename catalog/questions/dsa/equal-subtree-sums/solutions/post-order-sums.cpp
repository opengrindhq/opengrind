#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countEqualSubtreeSums(TreeNode* root) {
        if (!root) return 0;
        // Parents come before their children in `order`, so walk it backwards.
        vector<TreeNode*> order;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        unordered_map<TreeNode*, long long> sums;
        int count = 0;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            long long left = node->left ? sums[node->left] : 0;
            long long right = node->right ? sums[node->right] : 0;
            long long total = left + right + node->val;
            sums[node] = total;
            bool passes = left == node->val && right == node->val;
            if (passes) count++;
        }
        return count;
    }
};
