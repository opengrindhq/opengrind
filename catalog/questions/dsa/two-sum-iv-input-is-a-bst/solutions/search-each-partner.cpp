#include <stack>
using namespace std;

class Solution {
public:
    bool findTarget(TreeNode* root, int k) {
        stack<TreeNode*> pending;
        if (root != nullptr) {
            pending.push(root);
        }
        while (!pending.empty()) {
            TreeNode* node = pending.top();
            pending.pop();
            int partner = k - node->val;
            if (partner != node->val) {
                TreeNode* cur = root;
                while (cur != nullptr && cur->val != partner) {
                    cur = partner < cur->val ? cur->left : cur->right;
                }
                if (cur != nullptr) {
                    return true;
                }
            }
            if (node->left != nullptr) {
                pending.push(node->left);
            }
            if (node->right != nullptr) {
                pending.push(node->right);
            }
        }
        return false;
    }
};
