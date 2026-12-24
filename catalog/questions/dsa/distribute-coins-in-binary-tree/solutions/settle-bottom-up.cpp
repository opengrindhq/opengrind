#include <cstdlib>
using namespace std;

class Solution {
public:
    int distributeCoins(TreeNode* root) {
        moves = 0;
        settle(root);
        return moves;
    }

private:
    int moves = 0;

    // The coins this branch sends up. A negative value means it needs coins from above.
    int settle(TreeNode* node) {
        if (node == nullptr) return 0;
        int left = settle(node->left);
        int right = settle(node->right);
        int leftMoves = abs(left);
        int rightMoves = abs(right);
        moves += leftMoves + rightMoves;
        int surplus = node->val + left + right - 1;
        return surplus;
    }
};
