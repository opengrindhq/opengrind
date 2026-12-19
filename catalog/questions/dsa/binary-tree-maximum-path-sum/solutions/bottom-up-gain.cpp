#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPathSum(TreeNode* root) {
        vector<TreeNode*> order;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        // gain[node]: the best path that starts at node and goes down one side, or stops at node.
        unordered_map<TreeNode*, int> gain;
        int best = root->val;
        for (int i = (int)order.size() - 1; i >= 0; --i) {
            TreeNode* node = order[i];
            int left = node->left ? max(gain[node->left], 0) : 0;
            int right = node->right ? max(gain[node->right], 0) : 0;
            // bend: the best path whose highest node is this one, down both sides.
            int bend = node->val + left + right;
            best = max(best, bend);
            // up: what this node hands its parent, one side only.
            int up = node->val + max(left, right);
            gain[node] = up;
        }
        return best;
    }
};
