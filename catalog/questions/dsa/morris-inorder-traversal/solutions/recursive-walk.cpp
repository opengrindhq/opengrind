#include <vector>
using namespace std;

class Solution {
public:
    vector<int> inorderTraversal(TreeNode* root) {
        visit(root);
        return out;
    }

private:
    vector<int> out;

    void visit(TreeNode* node) {
        if (node == nullptr) return;
        visit(node->left);
        int value = node->val;
        out.push_back(value);
        visit(node->right);
    }
};
