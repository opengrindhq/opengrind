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
        vector<int> totals;
        for (TreeNode* node : nodes) {
            int total = 0;
            if (node->left) total += node->left->val;
            if (node->right) total += node->right->val;
            totals.push_back(total);
        }
        for (size_t i = 0; i < nodes.size(); i++) nodes[i]->val = totals[i];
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
