#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<TreeNode*> splitBst(TreeNode* root, int target) {
        auto [small, big] = split(root, target);
        return {small, big};
    }

private:
    // Splits the subtree at node. Returns the top of its small part and of its big part.
    pair<TreeNode*, TreeNode*> split(TreeNode* node, int target) {
        if (!node) return {nullptr, nullptr};
        pair<TreeNode*, TreeNode*> parts;
        if (node->val <= target) {
            auto [small, big] = split(node->right, target);
            node->right = small;
            parts = {node, big};
        } else {
            auto [small, big] = split(node->left, target);
            node->left = big;
            parts = {small, node};
        }
        return parts;
    }
};
