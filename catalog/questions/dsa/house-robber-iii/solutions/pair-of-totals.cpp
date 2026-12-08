#include <algorithm>
#include <utility>
using namespace std;

class Solution {
public:
    int rob(TreeNode* root) {
        pair<int, int> best = visit(root);
        return max(best.first, best.second);
    }

private:
    // first: best total with this chest opened; second: best total with it skipped.
    pair<int, int> visit(TreeNode* node) {
        if (node == nullptr) return {0, 0};
        pair<int, int> left = visit(node->left);
        pair<int, int> right = visit(node->right);
        int taken = node->val + left.second + right.second;
        int skipped = max(left.first, left.second) + max(right.first, right.second);
        return {taken, skipped};
    }
};
