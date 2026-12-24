#include <vector>
using namespace std;

class Solution {
public:
    vector<int> inorderTraversal(TreeNode* root) {
        visit(root);
        return result;
    }

private:
    vector<int> result;

    void visit(TreeNode* node) {
        if (node == nullptr) return;
        visit(node->left);
        int value = node->val;
        result.push_back(value);
        visit(node->right);
    }
};
