#include <climits>
#include <vector>

class Solution {
public:
    TreeNode* bstFromPreorder(std::vector<int>& preorder) {
        int pos = 0;
        return build(preorder, pos, LLONG_MIN, LLONG_MAX);
    }

    TreeNode* build(std::vector<int>& preorder, int& pos, long long low, long long high) {
        // The next value joins this subtree only if it lies strictly between the limits.
        if (pos == (int)preorder.size() || preorder[pos] <= low || preorder[pos] >= high) {
            return nullptr;
        }
        int value = preorder[pos];
        pos++;
        TreeNode* node = new TreeNode(value);
        node->left = build(preorder, pos, low, value);
        node->right = build(preorder, pos, value, high);
        return node;
    }
};
