#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> inorderTraversal(TreeNode* root) {
        vector<int> result;
        stack<TreeNode*> pending;
        TreeNode* node = root;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            TreeNode* top = pending.top();
            pending.pop();
            result.push_back(top->val);
            node = top->right;
        }
        return result;
    }
};
