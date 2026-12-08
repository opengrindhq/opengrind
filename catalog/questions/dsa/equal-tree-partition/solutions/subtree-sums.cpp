#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitEvenly(TreeNode* root) {
        // Collect the nodes parents first, so walking the list backwards visits children before their parents.
        vector<TreeNode*> order;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        unordered_map<TreeNode*, long long> total;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            long long s = node->val;
            if (node->left) s += total[node->left];
            if (node->right) s += total[node->right];
            total[node] = s;
        }
        long long whole = total[root];
        for (size_t i = 1; i < order.size(); i++) {
            if (2 * total[order[i]] == whole) return true;
        }
        return false;
    }
};
