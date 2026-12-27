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
            TreeNode* visited = pending.top();
            pending.pop();
            if (found) return visited->val;
            if (visited->val == target) found = true;
            node = visited->right;
        }
        return -1;
    }
};
