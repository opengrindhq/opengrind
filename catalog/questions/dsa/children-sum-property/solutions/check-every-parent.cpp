#include <vector>
using namespace std;

class Solution {
public:
    bool checkChildrenSum(TreeNode* root) {
        vector<TreeNode*> queue;
        queue.push_back(root);
        for (size_t i = 0; i < queue.size(); i++) {
            TreeNode* node = queue[i];
            if (node->left == NULL && node->right == NULL) continue;  // leaves have nothing to check
            int total = 0;
            if (node->left != NULL) {
                total += node->left->val;
                queue.push_back(node->left);
            }
            if (node->right != NULL) {
                total += node->right->val;
                queue.push_back(node->right);
            }
            if (node->val != total) return false;
        }
        return true;
    }
};
