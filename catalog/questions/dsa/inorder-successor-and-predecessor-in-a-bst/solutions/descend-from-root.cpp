#include <vector>
using namespace std;

class Solution {
public:
    vector<int> inorderNeighbors(TreeNode* root, int key) {
        int pred = -1;
        int succ = -1;
        TreeNode* node = root;
        while (node->val != key) {
            if (key < node->val) {
                succ = node->val;
                node = node->left;
            } else {
                pred = node->val;
                node = node->right;
            }
        }
        if (node->left) {
            TreeNode* cur = node->left;
            while (cur->right) cur = cur->right;
            pred = cur->val;
        }
        if (node->right) {
            TreeNode* cur = node->right;
            while (cur->left) cur = cur->left;
            succ = cur->val;
        }
        return {pred, succ};
    }
};
