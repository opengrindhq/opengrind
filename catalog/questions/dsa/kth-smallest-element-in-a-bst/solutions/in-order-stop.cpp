#include <stack>
using namespace std;

class Solution {
public:
    int kthSmallest(TreeNode* root, int k) {
        stack<TreeNode*> pending;
        TreeNode* node = root;
        int seen = 0;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            TreeNode* current = pending.top();
            pending.pop();
            seen++;
            if (seen == k) return current->val;
            node = current->right;
        }
        return -1;
    }
};
