class Solution {
public:
    TreeNode* reverseOddLevels(TreeNode* root) {
        if (root && root->left) {
            int nextLevel = 1;
            swapMirrored(root->left, root->right, nextLevel);
        }
        return root;
    }

private:
    // left and right sit on the same level and face each other.
    void swapMirrored(TreeNode* left, TreeNode* right, int level) {
        if (!left) return;
        bool odd = level % 2 == 1;
        if (odd) {
            int temp = left->val;
            left->val = right->val;
            right->val = temp;
        }
        int nextLevel = level + 1;
        swapMirrored(left->left, right->right, nextLevel);
        swapMirrored(left->right, right->left, nextLevel);
    }
};
