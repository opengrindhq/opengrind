#include <vector>
using namespace std;

class Solution {
public:
    int leftmostLeaf(TreeNode* root) {
        vector<TreeNode*> stack{root};
        while (true) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (!node->left && !node->right) return node->val;
            if (node->right) stack.push_back(node->right);
            if (node->left) stack.push_back(node->left);
        }
    }
};
