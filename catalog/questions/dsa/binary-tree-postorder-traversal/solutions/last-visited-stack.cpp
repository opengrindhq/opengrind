#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> postorderTraversal(TreeNode* root) {
        vector<int> result;
        stack<TreeNode*> pending;
        TreeNode* node = root;
        TreeNode* last = nullptr;
        while (!pending.empty() || node != nullptr) {
            while (node != nullptr) {
                pending.push(node);
                node = node->left;
            }
            TreeNode* top = pending.top();
            if (top->right != nullptr && top->right != last) {
                node = top->right;
            } else {
                result.push_back(top->val);
                last = top;
                pending.pop();
            }
        }
        return result;
    }
};
