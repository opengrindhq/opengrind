#include <algorithm>
#include <climits>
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
            TreeNode* parent = order[i];
            cost[parent] = 0;
            TreeNode* children[2] = {parent->left, parent->right};
            for (TreeNode* child : children) {
                if (!child) continue;
                int soFar = cost[parent];
                bool leaf = !child->left && !child->right;
                int below = leaf ? INT_MAX : cost[child];
                int price = min(child->val, below);
                int total = soFar + price;
                cost[parent] = total;
            }
        }
        return cost[root];
    }
};
