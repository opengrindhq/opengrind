#include <algorithm>
#include <utility>
using namespace std;

class Solution {
public:
    TreeNode* subtreeWithAllDeepest(TreeNode* root) {
        return walk(root).second;
    }

private:
    // Returns (height, top): the nodes on the longest way down from node, and the root of the
    // smallest subtree that holds all the deepest nodes at or below node.
    pair<int, TreeNode*> walk(TreeNode* node) {
        if (node == nullptr) return {0, nullptr};
        auto [leftHeight, leftTop] = walk(node->left);
        auto [rightHeight, rightTop] = walk(node->right);
        TreeNode* top;
        if (leftHeight > rightHeight) {
            top = leftTop;
        } else if (rightHeight > leftHeight) {
            top = rightTop;
        } else {
            // Both sides reach the same depth, so only this node holds all the deepest nodes.
            top = node;
        }
        int height = 1 + max(leftHeight, rightHeight);
        return {height, top};
    }
};
