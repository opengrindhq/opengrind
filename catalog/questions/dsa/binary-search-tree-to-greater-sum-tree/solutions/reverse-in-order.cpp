class Solution {
public:
    TreeNode* bstToGst(TreeNode* root) {
        int total = 0;
        visit(root, total);
        return root;
    }

private:
    void visit(TreeNode* node, int& total) {
        if (node == nullptr) return;
        visit(node->right, total);
        int original = node->val;
        total += original;
        node->val = total;
        visit(node->left, total);
    }
};
