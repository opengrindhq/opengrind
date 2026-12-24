#include <algorithm>
using namespace std;

class Solution {
    // The fewest nodes on a way down from node to a leaf, node itself included.
    int nearest(TreeNode* node) {
        if (node == nullptr) return 0;
        int left = nearest(node->left);
        int right = nearest(node->right);
        // A missing side has no leaf in it, so its 0 must not be taken.
        int below;
        if (node->left == nullptr) below = right;
        else if (node->right == nullptr) below = left;
        else below = min(left, right);
        int depth = 1 + below;
        return depth;
    }

public:
    int minDepth(TreeNode* root) {
        return nearest(root);
    }
};
