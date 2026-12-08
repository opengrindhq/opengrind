#include <vector>
using namespace std;

class Solution {
    void collectLeaves(TreeNode* node, vector<int>& out) {
        if (node == nullptr) return;
        if (node->left == nullptr && node->right == nullptr) {
            out.push_back(node->val);
            return;
        }
        collectLeaves(node->left, out);
        collectLeaves(node->right, out);
    }

public:
    vector<int> boundaryOfBinaryTree(TreeNode* root) {
        vector<int> result;
        if (root == nullptr) return result;
        result.push_back(root->val);

        TreeNode* node = root->left;
        while (node != nullptr && (node->left != nullptr || node->right != nullptr)) {
            result.push_back(node->val);
            node = node->left != nullptr ? node->left : node->right;
        }

        collectLeaves(root->left, result);
        collectLeaves(root->right, result);

        vector<int> right;
        node = root->right;
        while (node != nullptr && (node->left != nullptr || node->right != nullptr)) {
            right.push_back(node->val);
            node = node->right != nullptr ? node->right : node->left;
        }
        result.insert(result.end(), right.rbegin(), right.rend());
        return result;
    }
};
