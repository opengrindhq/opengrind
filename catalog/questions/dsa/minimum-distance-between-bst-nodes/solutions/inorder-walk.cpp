#include <algorithm>
#include <climits>
#include <stack>
using namespace std;

class Solution {
public:
    int minDiffInBST(TreeNode* root) {
        stack<TreeNode*> pending;
        int best = INT_MAX;
        bool hasPrev = false;
        int prev = 0;
        TreeNode* node = root;
        // Left, then node, then right: the values come out from smallest to largest.
        while (node != nullptr || !pending.empty()) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            TreeNode* current = pending.top();
            pending.pop();
            int value = current->val;
            if (hasPrev) {
                int gap = value - prev;
                best = min(best, gap);
            }
            prev = value;
            hasPrev = true;
            node = current->right;
        }
        return best;
    }
};
