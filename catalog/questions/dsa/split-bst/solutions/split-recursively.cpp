#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<TreeNode*> splitBst(TreeNode* root, int target) {
        auto parts = split(root, target);
        return {parts.first, parts.second};
    }

private:
    // Returns the roots of the small part and the big part of the subtree at node.
    pair<TreeNode*, TreeNode*> split(TreeNode* node, int target) {
        if (!node) return {nullptr, nullptr};
        if (node->val <= target) {
            auto parts = split(node->right, target);
            node->right = parts.first;
            return {node, parts.second};
        }
        auto parts = split(node->left, target);
        node->left = parts.second;
        return {parts.first, node};
    }
};
