#include <algorithm>
using namespace std;

class Solution {
public:
    int largestAllOnesSubtree(TreeNode* tree) {
        int best = 0;
        visit(tree, best);
        return best;
    }
private:
    // Reports the size of the island with this node on top, or -1 when its subtree holds water.
    int visit(TreeNode* node, int& best) {
        if (node == nullptr) return 0;
        int left = visit(node->left, best);
        int right = visit(node->right, best);
        bool isIsland = node->val == 1 && left >= 0 && right >= 0;
        int report = isIsland ? left + right + 1 : -1;
        best = max(best, report);
        return report;
    }
};
