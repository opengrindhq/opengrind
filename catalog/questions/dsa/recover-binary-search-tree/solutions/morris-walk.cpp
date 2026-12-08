class Solution {
public:
    void recoverTree(TreeNode* root) {
        TreeNode* first = nullptr;
        TreeNode* second = nullptr;
        TreeNode* previous = nullptr;
        auto visit = [&](TreeNode* node) {
            if (previous != nullptr && previous->val > node->val) {
                if (first == nullptr) first = previous;
                second = node;
            }
            previous = node;
        };

        TreeNode* node = root;
        while (node != nullptr) {
            if (node->left == nullptr) {
                visit(node);
                node = node->right;
            } else {
                TreeNode* predecessor = node->left;
                while (predecessor->right != nullptr && predecessor->right != node) {
                    predecessor = predecessor->right;
                }
                if (predecessor->right == nullptr) {
                    predecessor->right = node;
                    node = node->left;
                } else {
                    predecessor->right = nullptr;
                    visit(node);
                    node = node->right;
                }
            }
        }
        if (first != nullptr && second != nullptr) {
            int swapped = first->val;
            first->val = second->val;
            second->val = swapped;
        }
    }
};
