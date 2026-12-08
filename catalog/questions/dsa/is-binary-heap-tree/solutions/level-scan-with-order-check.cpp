#include <queue>
using namespace std;

class Solution {
public:
    bool isHeap(TreeNode* root) {
        if (root == nullptr) return true;
        queue<TreeNode*> q;
        q.push(root);
        bool gap = false, isMax = true, isMin = true;
        while (!q.empty()) {
            TreeNode* node = q.front();
            q.pop();
            if (node == nullptr) { gap = true; continue; }
            if (gap) return false;
            TreeNode* kids[2] = {node->left, node->right};
            for (TreeNode* child : kids) {
                if (child != nullptr) {
                    if (node->val <= child->val) isMax = false;
                    if (node->val >= child->val) isMin = false;
                }
                q.push(child);
            }
        }
        return isMax || isMin;
    }
};
