#include <algorithm>
using namespace std;

class Solution {
public:
    int maxPathSumBetweenLeaves(TreeNode* root) {
        int best = -1;
        bestBelow(root, best);
        return best;
    }

    // up: the largest sum on a path down from this node to a leaf, this node included.
    int bestBelow(TreeNode* node, int& best) {
        if (node->left == nullptr && node->right == nullptr) {
            int up = node->val;
            return up;
        }
        if (node->left == nullptr) {
            int right = bestBelow(node->right, best);
            int up = node->val + right;
            return up;
        }
        if (node->right == nullptr) {
            int left = bestBelow(node->left, best);
            int up = node->val + left;
            return up;
        }
        int left = bestBelow(node->left, best);
        int right = bestBelow(node->right, best);
        // total: the largest path whose highest node is this one.
        int total = left + node->val + right;
        best = max(best, total);
        // A path that goes on to the parent can use only one side.
        int up = node->val + max(left, right);
        return up;
    }
};
