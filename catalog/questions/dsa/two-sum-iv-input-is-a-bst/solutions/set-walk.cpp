#include <stack>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool findTarget(TreeNode* root, int k) {
        unordered_set<int> seen;
        stack<TreeNode*> pending;
        if (root != nullptr) {
            pending.push(root);
        }
        while (!pending.empty()) {
            TreeNode* node = pending.top();
            pending.pop();
            int partner = k - node->val;
            if (seen.count(partner) > 0) {
                return true;
            }
            seen.insert(node->val);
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
