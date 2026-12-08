class Solution {
public:
    TreeNode* trimBst(TreeNode* root, int low, int high) {
        if (root == nullptr) return nullptr;
        // Every node on the left of a too-small root is smaller still.
        if (root->val < low) return trimBst(root->right, low, high);
        if (root->val > high) return trimBst(root->left, low, high);
        root->left = trimBst(root->left, low, high);
        root->right = trimBst(root->right, low, high);
        return root;
    }
};
