#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumTree(TreeNode* root) {
        vector<TreeNode*> nodes;
        stack<TreeNode*> todo;
        if (root) todo.push(root);
        while (!todo.empty()) {
            TreeNode* node = todo.top();
            todo.pop();
            nodes.push_back(node);
            if (node->left) todo.push(node->left);
            if (node->right) todo.push(node->right);
        }
        // Read only: every child still holds its original value.
        vector<int> totals;
        for (TreeNode* node : nodes) {
            int left = node->left ? node->left->val : 0;
            int right = node->right ? node->right->val : 0;
            int total = left + right;
            totals.push_back(total);
        }
        // Every total is noted, so the original values can go.
        for (size_t i = 0; i < nodes.size(); i++) {
            int newValue = totals[i];
            nodes[i]->val = newValue;
        }
        vector<int> result;
        if (root) todo.push(root);
        while (!todo.empty()) {
            TreeNode* node = todo.top();
            todo.pop();
            result.push_back(node->val);
            if (node->right) todo.push(node->right);
            if (node->left) todo.push(node->left);
        }
        return result;
    }
};
