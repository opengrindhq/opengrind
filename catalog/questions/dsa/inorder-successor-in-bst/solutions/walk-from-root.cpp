using namespace std;

class Solution {
public:
    TreeNode* inorderSuccessor(TreeNode* root, TreeNode* p) {
        TreeNode* candidate = nullptr;
        TreeNode* node = root;
        while (node != nullptr) {
            if (node->val > p->val) {
                candidate = node;
                node = node->left;
            } else {
                node = node->right;
            }
        }
        return candidate;
    }
};
