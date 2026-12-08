class Solution {
public:
    int ceilInBst(TreeNode* root, int key) {
        int best = -1;
        TreeNode* node = root;
        while (node) {
            if (node->val >= key) {
                best = node->val;
                node = node->left;
            } else {
                node = node->right;
            }
        }
        return best;
    }
};
