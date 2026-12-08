#include <cstdlib>
using namespace std;

class Solution {
public:
    int distributeCoins(TreeNode* root) {
        moves = 0;
        settle(root);
        return moves;
    }

    // The coins this branch sends up. A negative value means it needs coins from above.
    int settle(TreeNode* node) {
        if (node == nullptr) return 0;
        int left = settle(node->left);
        int right = settle(node->right);
        moves += abs(left) + abs(right);
        return node->val + left + right - 1;
    }

    int moves = 0;
};
