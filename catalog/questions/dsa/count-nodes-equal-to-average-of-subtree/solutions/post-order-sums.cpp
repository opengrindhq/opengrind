#include <utility>
using namespace std;

class Solution {
public:
    int averageOfSubtree(TreeNode* root) {
        count = 0;
        visit(root);
        return count;
    }

private:
    int count = 0;

    // Returns {sum, size} of the subtree at node.
    pair<long long, long long> visit(TreeNode* node) {
        if (!node) return {0, 0};
        auto [ls, lc] = visit(node->left);
        auto [rs, rc] = visit(node->right);
        long long sum = ls + rs + node->val;
        long long size = lc + rc + 1;
        if (node->val == sum / size) count++;
        return {sum, size};
    }
};
