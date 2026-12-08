#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    unordered_map<TreeNode*, int> height;

    int h(TreeNode* node) {
        return node ? height[node] : 0;
    }

    void update(TreeNode* node) {
        height[node] = 1 + max(h(node->left), h(node->right));
    }

    TreeNode* rotateRight(TreeNode* y) {
        TreeNode* x = y->left;
        y->left = x->right;
        x->right = y;
        update(y);
        update(x);
        return x;
    }

    TreeNode* rotateLeft(TreeNode* x) {
        TreeNode* y = x->right;
        x->right = y->left;
        y->left = x;
        update(x);
        update(y);
        return y;
    }

    TreeNode* insert(TreeNode* node, int value) {
        if (!node) {
            TreeNode* leaf = new TreeNode(value, nullptr, nullptr);
            height[leaf] = 1;
            return leaf;
        }
        if (value < node->val) node->left = insert(node->left, value);
        else node->right = insert(node->right, value);
        update(node);
        int balance = h(node->left) - h(node->right);
        if (balance > 1) {
            if (value < node->left->val) return rotateRight(node);
            node->left = rotateLeft(node->left);
            return rotateRight(node);
        }
        if (balance < -1) {
            if (value >= node->right->val) return rotateLeft(node);
            node->right = rotateRight(node->right);
            return rotateLeft(node);
        }
        return node;
    }

public:
    TreeNode* buildAvl(vector<int>& values) {
        TreeNode* root = nullptr;
        for (int value : values) root = insert(root, value);
        return root;
    }
};
