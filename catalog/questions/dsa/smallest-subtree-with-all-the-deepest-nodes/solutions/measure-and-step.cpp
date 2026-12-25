#include <algorithm>
using namespace std;

class Solution {
public:
    TreeNode* subtreeWithAllDeepest(TreeNode* root) {
        TreeNode* node = root;
        while (true) {
            int left = height(node->left);
            int right = height(node->right);
            // Both sides reach the deepest level, so only this node holds all the deepest nodes.
            if (left == right) return node;
            if (left > right) {
                node = node->left;
            } else {
                node = node->right;
            }
        }
    }

private:
    // The number of nodes on the longest way down from node.
    int height(TreeNode* node) {
        if (node == nullptr) return 0;
        return 1 + max(height(node->left), height(node->right));
    }
};
