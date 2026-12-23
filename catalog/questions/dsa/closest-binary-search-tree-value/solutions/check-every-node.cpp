#include <cstdlib>
#include <vector>

class Solution {
public:
    int closestValue(TreeNode* root, int target) {
        TreeNode* best = root;
        std::vector<TreeNode*> waiting = {root};
        while (!waiting.empty()) {
            TreeNode* node = waiting.back();
            waiting.pop_back();
            long long gap = llabs((long long)node->val - target);
            long long bestGap = llabs((long long)best->val - target);
            if (gap < bestGap || (gap == bestGap && node->val < best->val)) {
                best = node;
            }
            if (node->right) waiting.push_back(node->right);
            if (node->left) waiting.push_back(node->left);
        }
        return best->val;
    }
};
