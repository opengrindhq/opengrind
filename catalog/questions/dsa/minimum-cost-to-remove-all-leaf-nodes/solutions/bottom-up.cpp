#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minLeafCut(TreeNode* root) {
        if (!root) return 0;
        vector<TreeNode*> order;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        unordered_map<TreeNode*, int> cost;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            int total = 0;
            TreeNode* kids[2] = {node->left, node->right};
            for (TreeNode* child : kids) {
                if (!child) continue;
                if (!child->left && !child->right) total += child->val;
                else total += min(child->val, cost[child]);
            }
            cost[node] = total;
        }
        return cost[root];
    }
};
