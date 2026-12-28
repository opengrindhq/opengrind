#include <queue>
using namespace std;

class Solution {
public:
    bool isHeap(TreeNode* root) {
        if (root == nullptr) return true;
        // Missing children wait here too, so the walk reads every gap in its place.
        queue<TreeNode*> pending;
        pending.push(root);
        bool gap = false, isMax = true, isMin = true;
        while (!pending.empty()) {
            TreeNode* node = pending.front();
            pending.pop();
            if (node == nullptr) { gap = true; continue; }
            if (gap) return false;
            TreeNode* kids[2] = {node->left, node->right};
            for (TreeNode* child : kids) {
                if (child != nullptr) {
                    if (node->val <= child->val) isMax = false;
                    if (node->val >= child->val) isMin = false;
                }
                pending.push(child);
            }
        }
        return isMax || isMin;
    }
};
