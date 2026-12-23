#include <algorithm>
using namespace std;

class Solution {
public:
    int diameterOfBinaryTree(TreeNode* root) {
        int best = 0;
        depth(root, best);
        return best;
    }

private:
    int depth(TreeNode* node, int& best) {
        if (node == nullptr) {
            return 0;
        }
        int left = depth(node->left, best);
        int right = depth(node->right, best);
        // bend: the longest path whose highest node is this one.
        int bend = left + right;
        best = max(best, bend);
        // up: what this node hands its parent, its taller side plus the edge to the parent.
        int up = 1 + max(left, right);
        return up;
    }
};
