#include <vector>
using namespace std;

class Solution {
    vector<int> leaves;

    void visit(TreeNode* node) {
        if (!node->left && !node->right) leaves.push_back(node->val);
        if (node->left) visit(node->left);
        if (node->right) visit(node->right);
    }

public:
    int leftmostLeaf(TreeNode* root) {
        leaves.clear();
        visit(root);
        return leaves[0];
    }
};
