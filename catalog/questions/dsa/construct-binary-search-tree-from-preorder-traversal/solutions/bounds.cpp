#include <climits>
#include <vector>

class Solution {
public:
    TreeNode* bstFromPreorder(std::vector<int>& preorder) {
        int pos = 0;
        return build(preorder, pos, LLONG_MIN, LLONG_MAX);
    }

    TreeNode* build(std::vector<int>& preorder, int& pos, long long low, long long high) {
        if (pos == (int)preorder.size() || preorder[pos] <= low || preorder[pos] >= high) {
            return nullptr;
        }
        TreeNode* node = new TreeNode(preorder[pos++]);
        node->left = build(preorder, pos, low, node->val);
        node->right = build(preorder, pos, node->val, high);
        return node;
    }
};
