#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int sumNumbers(TreeNode* root) {
        int total = 0;
        vector<pair<TreeNode*, string>> stack;
        stack.push_back({root, to_string(root->val)});
        while (!stack.empty()) {
            TreeNode* node = stack.back().first;
            string digits = stack.back().second;
            stack.pop_back();
            if (!node->left && !node->right) {
                total += stoi(digits);
                continue;
            }
            if (node->right) stack.push_back({node->right, digits + to_string(node->right->val)});
            if (node->left) stack.push_back({node->left, digits + to_string(node->left->val)});
        }
        return total;
    }
};
