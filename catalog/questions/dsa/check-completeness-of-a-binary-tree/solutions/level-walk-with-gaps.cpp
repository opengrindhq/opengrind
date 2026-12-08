#include <queue>
using namespace std;

class Solution {
public:
    bool isCompleteTree(TreeNode* root) {
        // Missing children go into the queue as nullptr, so the walk sees every gap in order.
        queue<TreeNode*> pending;
        pending.push(root);
        bool sawGap = false;
        while (!pending.empty()) {
            TreeNode* node = pending.front();
            pending.pop();
            if (node == nullptr) {
                sawGap = true;
                continue;
            }
            if (sawGap) return false;
            pending.push(node->left);
            pending.push(node->right);
        }
        return true;
    }
};
