#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitEvenly(TreeNode* root) {
        // Parents come before their children in this order, so reading it backwards handles children first.
        vector<TreeNode*> order;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        unordered_map<TreeNode*, long long> totalOf;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            long long left = node->left ? totalOf[node->left] : 0;
            long long right = node->right ? totalOf[node->right] : 0;
            long long total = node->val + left + right;
            totalOf[node] = total;
        }
        long long whole = totalOf[root];
        // The root comes first in the list. It has no edge above it, so it is skipped.
        for (size_t i = 1; i < order.size(); i++) {
            TreeNode* cut = order[i];
            long long below = totalOf[cut];
            long long rest = whole - below;
            if (below == rest) return true;
        }
        return false;
    }
};
