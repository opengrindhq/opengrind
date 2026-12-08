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
        total += node->val;
        node->val = total;
        visit(node->left, total);
    }
};
