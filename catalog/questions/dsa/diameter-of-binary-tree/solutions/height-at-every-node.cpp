#include <algorithm>
using namespace std;

class Solution {
public:
    int diameterOfBinaryTree(TreeNode* root) {
        return best(root);
    }

private:
    // The most nodes on a way down from node, which is also the edges from its parent down to there.
    int height(TreeNode* node) {
        if (node == nullptr) {
            return 0;
        }
        return 1 + max(height(node->left), height(node->right));
    }

    int best(TreeNode* node) {
        if (node == nullptr) {
            return 0;
        }
        int left = height(node->left);
        int right = height(node->right);
        // bend: the longest path whose highest node is this one.
        int bend = left + right;
        return max(bend, max(best(node->left), best(node->right)));
    }
};
