#include <utility>
using namespace std;

class Solution {
public:
    TreeNode* subtreeWithAllDeepest(TreeNode* root) {
        return walk(root).second;
    }

private:
    // Returns (height of this subtree, root of the smallest subtree holding all its deepest nodes).
    pair<int, TreeNode*> walk(TreeNode* node) {
        if (node == nullptr) return {0, nullptr};
        auto left = walk(node->left);
        auto right = walk(node->right);
        if (left.first > right.first) return {left.first + 1, left.second};
        if (right.first > left.first) return {right.first + 1, right.second};
        // Both sides reach the same depth, so only this node holds all the deepest nodes.
        return {left.first + 1, node};
    }
};
