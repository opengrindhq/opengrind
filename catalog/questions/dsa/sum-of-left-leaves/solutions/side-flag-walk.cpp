#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfLeftLeaves(TreeNode* root) {
        if (!root) {
            return 0;
        }
        int total = 0;
        // Each entry pairs a node with whether it is the left child of its parent. The root has no parent.
        vector<pair<TreeNode*, bool>> stack;
        stack.push_back({root, false});
        while (!stack.empty()) {
            pair<TreeNode*, bool> top = stack.back();
            stack.pop_back();
            TreeNode* node = top.first;
            bool isLeft = top.second;
            if (!node->left && !node->right) {
                if (isLeft) {
                    total += node->val;
                }
                continue;
            }
            if (node->left) {
                stack.push_back({node->left, true});
            }
            if (node->right) {
                stack.push_back({node->right, false});
            }
        }
        return total;
    }
};
