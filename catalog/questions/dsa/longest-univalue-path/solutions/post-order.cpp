#include <algorithm>
using namespace std;

class Solution {
public:
    int longestUnivaluePath(TreeNode* root) {
        best = 0;
        down(root);
        return best;
    }

    // Longest run of equal values going down from node, in edges.
    int down(TreeNode* node) {
        if (node == nullptr) {
            return 0;
        }
        int left = down(node->left);
        int right = down(node->right);
        // A branch counts only when its child holds the same value as node.
        int leftRun = (node->left != nullptr && node->left->val == node->val) ? left + 1 : 0;
        int rightRun = (node->right != nullptr && node->right->val == node->val) ? right + 1 : 0;
        // bend: the longest equal-value path whose highest node is this one.
        int bend = leftRun + rightRun;
        best = max(best, bend);
        // up: what this node hands its parent, its longer side only.
        int up = max(leftRun, rightRun);
        return up;
    }

private:
    int best = 0;
};
