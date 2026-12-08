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
    int visit(TreeNode* node, int& best) {
        if (node == nullptr) return 0;
        int left = visit(node->left, best);
        int right = visit(node->right, best);
        if (node->val == 1 && left >= 0 && right >= 0) {
            int size = left + right + 1;
            best = max(best, size);
            return size;
        }
        return -1;
    }
};
