class Solution {
public:
    TreeNode* toSumTree(TreeNode* root) {
        visit(root);
        return root;
    }

private:
    int subtreeTotal(TreeNode* node) {
        if (!node) return 0;
        return node->val + subtreeTotal(node->left) + subtreeTotal(node->right);
    }

    void visit(TreeNode* node) {
        if (!node) return;
        int left = subtreeTotal(node->left);
        int right = subtreeTotal(node->right);
        int newValue = left + right;
        node->val = newValue;
        visit(node->left);
        visit(node->right);
    }
};
