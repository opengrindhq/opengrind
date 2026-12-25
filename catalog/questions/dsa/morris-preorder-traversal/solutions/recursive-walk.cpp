#include <vector>
using namespace std;

class Solution {
public:
    vector<int> preorderTraversal(TreeNode* root) {
        visit(root);
        return out;
    }

private:
    vector<int> out;

    void visit(TreeNode* node) {
        if (!node) return;
        int value = node->val;
        out.push_back(value);
        visit(node->left);
        visit(node->right);
    }
};
