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

    // Adds up the whole subtree, from nothing.
    pair<long long, long long> totals(TreeNode* node) {
        if (!node) return {0, 0};
        auto [leftSum, leftSize] = totals(node->left);
        auto [rightSum, rightSize] = totals(node->right);
        return {leftSum + rightSum + node->val, leftSize + rightSize + 1};
    }

    void visit(TreeNode* node) {
        if (!node) return;
        auto [total, size] = totals(node);
        long long average = total / size;
        bool matches = node->val == average;
        if (matches) count++;
        visit(node->left);
        visit(node->right);
    }
};
