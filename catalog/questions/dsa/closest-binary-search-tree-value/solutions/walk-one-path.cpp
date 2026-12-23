#include <cstdlib>

class Solution {
public:
    int closestValue(TreeNode* root, int target) {
        TreeNode* best = root;
        TreeNode* node = root;
        while (node) {
            long long gap = llabs((long long)node->val - target);
            long long bestGap = llabs((long long)best->val - target);
            if (gap < bestGap || (gap == bestGap && node->val < best->val)) {
                best = node;
            }
            // The side not taken holds only values farther from the target than this node.
            node = target < node->val ? node->left : node->right;
        }
        return best->val;
    }
};
