#include <stack>
using namespace std;

class Solution {
public:
    int inorderSuccessor(TreeNode* root, int target) {
        stack<TreeNode*> pending;
        TreeNode* node = root;
        bool found = false;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            node = pending.top();
            pending.pop();
            if (found) return node->val;
            if (node->val == target) found = true;
            node = node->right;
        }
        return -1;
    }
};
