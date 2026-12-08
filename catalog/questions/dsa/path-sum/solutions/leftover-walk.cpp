#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasPathSum(TreeNode* root, int targetSum) {
        if (root == nullptr) {
            return false;
        }
        vector<pair<TreeNode*, int>> stack = {{root, targetSum - root->val}};
        while (!stack.empty()) {
            pair<TreeNode*, int> top = stack.back();
            stack.pop_back();
            TreeNode* node = top.first;
            int leftover = top.second;
            if (node->left == nullptr && node->right == nullptr) {
                if (leftover == 0) {
                    return true;
                }
                continue;
            }
            if (node->right != nullptr) {
                stack.push_back({node->right, leftover - node->right->val});
            }
            if (node->left != nullptr) {
                stack.push_back({node->left, leftover - node->left->val});
            }
        }
        return false;
    }
};
