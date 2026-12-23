#include <vector>

class Solution {
public:
    TreeNode* bstFromPreorder(std::vector<int>& preorder) {
        return build(preorder, 0, (int)preorder.size());
    }

    // preorder[lo] up to, but not including, preorder[hi] is exactly one subtree.
    TreeNode* build(std::vector<int>& preorder, int lo, int hi) {
        if (lo >= hi) {
            return nullptr;
        }
        int root = preorder[lo];
        // Values below the root come first, then values above it: binary search for the first one above.
        int a = lo + 1, b = hi;
        while (a < b) {
            int mid = (a + b) / 2;
            if (preorder[mid] > root) {
                b = mid;
            } else {
                a = mid + 1;
            }
        }
        // The right block starts here. When no value is above the root, this is the end of the piece.
        int split = a;
        TreeNode* node = new TreeNode(root);
        node->left = build(preorder, lo + 1, split);
        node->right = build(preorder, split, hi);
        return node;
    }
};
