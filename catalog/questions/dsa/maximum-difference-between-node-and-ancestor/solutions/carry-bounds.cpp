#include <algorithm>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAncestorDiff(TreeNode* root) {
        int best = 0;
        // Each entry: a node, and the smallest and largest value above it. Nothing is above the root, so it gets its own.
        vector<tuple<TreeNode*, int, int>> stack{{root, root->val, root->val}};
        while (!stack.empty()) {
            auto [node, low, high] = stack.back();
            stack.pop_back();
            int over = node->val - low;
            int under = high - node->val;
            int gap = max(over, under);
            best = max(best, gap);
            // This node is above its children, so it counts for them.
            int nextLow = min(low, node->val);
            int nextHigh = max(high, node->val);
            if (node->left) stack.push_back({node->left, nextLow, nextHigh});
            if (node->right) stack.push_back({node->right, nextLow, nextHigh});
        }
        return best;
    }
};
