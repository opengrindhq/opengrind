#include <cstdlib>

class Solution {
public:
    int closestValue(TreeNode* root, int target) {
        long long best = root->val;
        TreeNode* node = root;
        while (node) {
            long long newGap = llabs((long long)node->val - target);
            long long bestGap = llabs(best - target);
            if (newGap < bestGap || (newGap == bestGap && node->val < best)) {
                best = node->val;
            }
            node = target < node->val ? node->left : node->right;
        }
        return (int)best;
    }
};
