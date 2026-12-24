class Solution {
public:
    TreeNode* trimBst(TreeNode* root, int low, int high) {
        if (root == nullptr) return nullptr;
        int val = root->val;
        // kept is the top of what is left of this part of the tree.
        TreeNode* kept;
        if (val < low) {
            // Every node on the left is smaller still, so only the right side can hold values in range.
            kept = trimBst(root->right, low, high);
        } else if (val > high) {
            // Every node on the right is larger still.
            kept = trimBst(root->left, low, high);
        } else {
            root->left = trimBst(root->left, low, high);
            root->right = trimBst(root->right, low, high);
            kept = root;
        }
        return kept;
    }
};
