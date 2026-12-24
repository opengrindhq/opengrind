#include <algorithm>
#include <utility>
using namespace std;

class Solution {
public:
    int rob(TreeNode* root) {
        auto totals = visit(root);
        return max(totals.first, totals.second);
    }

private:
    // Returns {most gold from this subtree with this chest opened, most with it skipped}.
    pair<int, int> visit(TreeNode* node) {
        if (node == nullptr) return {0, 0};
        auto [openedLeft, skippedLeft] = visit(node->left);
        auto [openedRight, skippedRight] = visit(node->right);
        int opened = node->val + skippedLeft + skippedRight;
        int bestLeft = max(openedLeft, skippedLeft);
        int bestRight = max(openedRight, skippedRight);
        int skipped = bestLeft + bestRight;
        return {opened, skipped};
    }
};
