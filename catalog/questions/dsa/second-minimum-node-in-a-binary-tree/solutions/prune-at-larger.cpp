#include <vector>
using namespace std;

class Solution {
public:
    int findSecondMinimumValue(TreeNode* root) {
        int smallest = root->val;
        int second = -1;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->val != smallest) {
                if (second == -1 || node->val < second) second = node->val;
                continue;
            }
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        return second;
    }
};
