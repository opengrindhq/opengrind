#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int sumNumbers(TreeNode* root) {
        int total = 0;
        vector<pair<TreeNode*, int>> stack;
        stack.push_back({root, root->val});
        while (!stack.empty()) {
            TreeNode* node = stack.back().first;
            int number = stack.back().second;
            stack.pop_back();
            if (!node->left && !node->right) {
                total += number;
                continue;
            }
            if (node->right) stack.push_back({node->right, number * 10 + node->right->val});
            if (node->left) stack.push_back({node->left, number * 10 + node->left->val});
        }
        return total;
    }
};
