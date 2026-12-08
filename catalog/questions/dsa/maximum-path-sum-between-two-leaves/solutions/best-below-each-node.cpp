#include <algorithm>
using namespace std;

class Solution {
public:
    int maxPathSumBetweenLeaves(TreeNode* root) {
        int best = -1;
        bestBelow(root, best);
        return best;
    }

    int bestBelow(TreeNode* node, int& best) {
        if (node->left == nullptr && node->right == nullptr) {
            return node->val;
        }
        if (node->left == nullptr) {
            return node->val + bestBelow(node->right, best);
        }
        if (node->right == nullptr) {
            return node->val + bestBelow(node->left, best);
        }
        int left = bestBelow(node->left, best);
        int right = bestBelow(node->right, best);
        best = max(best, left + node->val + right);
        return node->val + max(left, right);
    }
};
