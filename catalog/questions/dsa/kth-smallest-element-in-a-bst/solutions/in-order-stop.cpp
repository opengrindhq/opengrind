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
            node = pending.top();
            pending.pop();
            seen++;
            if (seen == k) return node->val;
            node = node->right;
        }
        return -1;
    }
};
