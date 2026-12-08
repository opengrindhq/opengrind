#include <algorithm>
using namespace std;

class Solution {
public:
    int diameterOfBinaryTree(TreeNode* root) {
        int best = 0;
        depth(root, best);
        return best;
    }

private:
    int depth(TreeNode* node, int& best) {
        if (node == nullptr) {
            return 0;
        }
        int left = depth(node->left, best);
        int right = depth(node->right, best);
        best = max(best, left + right);
        return 1 + max(left, right);
    }
};
