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

    // Returns the sum and the size of the subtree at node.
    pair<long long, long long> visit(TreeNode* node) {
        if (!node) return {0, 0};
        auto [leftSum, leftSize] = visit(node->left);
        auto [rightSum, rightSize] = visit(node->right);
        long long total = leftSum + rightSum + node->val;
        long long size = leftSize + rightSize + 1;
        long long average = total / size;
        bool matches = node->val == average;
        if (matches) count++;
        return {total, size};
    }
};
