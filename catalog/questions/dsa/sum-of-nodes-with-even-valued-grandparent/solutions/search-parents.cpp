#include <vector>
using namespace std;

class Solution {
    TreeNode* root = nullptr;
    int looks = 0;  // how many nodes all the searches looked at

    TreeNode* parentOf(TreeNode* child) {
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            looks++;
            if (node->left == child || node->right == child) return node;
            for (TreeNode* below : {node->left, node->right}) {
                if (below != nullptr) stack.push_back(below);
            }
        }
        return nullptr;
    }

public:
    int sumEvenGrandparent(TreeNode* root) {
        this->root = root;
        looks = 0;
        int total = 0;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            TreeNode* parent = parentOf(node);
            TreeNode* grand = parent != nullptr ? parentOf(parent) : nullptr;
            if (grand != nullptr && grand->val % 2 == 0) total += node->val;
            for (TreeNode* child : {node->left, node->right}) {
                if (child != nullptr) stack.push_back(child);
            }
        }
        return total;
    }
};
