#include <vector>
using namespace std;

class Solution {
    void collectLeaves(TreeNode* node, vector<int>& result) {
        if (node == nullptr) return;
        bool leaf = node->left == nullptr && node->right == nullptr;
        if (leaf) {
            result.push_back(node->val);
            return;
        }
        collectLeaves(node->left, result);
        collectLeaves(node->right, result);
    }

public:
    vector<int> boundaryOfBinaryTree(TreeNode* root) {
        vector<int> result;
        if (root == nullptr) return result;
        result.push_back(root->val);

        // The left side, top down, up to its first leaf.
        TreeNode* leftNode = root->left;
        while (leftNode != nullptr && (leftNode->left != nullptr || leftNode->right != nullptr)) {
            result.push_back(leftNode->val);
            leftNode = leftNode->left != nullptr ? leftNode->left : leftNode->right;
        }

        // The leaves, left to right. Starting below the root keeps a lone root from counting as a leaf.
        collectLeaves(root->left, result);
        collectLeaves(root->right, result);

        // The right side is met top down, so it is held in a list of its own and added in reverse.
        vector<int> right;
        TreeNode* rightNode = root->right;
        while (rightNode != nullptr && (rightNode->left != nullptr || rightNode->right != nullptr)) {
            right.push_back(rightNode->val);
            rightNode = rightNode->right != nullptr ? rightNode->right : rightNode->left;
        }
        result.insert(result.end(), right.rbegin(), right.rend());
        return result;
    }
};
