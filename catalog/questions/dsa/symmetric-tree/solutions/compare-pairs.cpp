class Solution {
public:
    bool mirrors(TreeNode* a, TreeNode* b) {
        if (!a || !b) return a == b;
        return a->val == b->val && mirrors(a->left, b->right) && mirrors(a->right, b->left);
    }

    bool isSymmetric(TreeNode* root) {
        return mirrors(root->left, root->right);
    }
};
