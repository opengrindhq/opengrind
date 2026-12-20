#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // Every value in the subtree below this node, found without recursion.
    vector<int> under(TreeNode* node) {
        vector<int> out;
        vector<TreeNode*> stack = {node};
        while (!stack.empty()) {
            TreeNode* cur = stack.back();
            stack.pop_back();
            out.push_back(cur->val);
            if (cur->left != nullptr) stack.push_back(cur->left);
            if (cur->right != nullptr) stack.push_back(cur->right);
        }
        return out;
    }

public:
    bool isValidBst(TreeNode* root) {
        vector<TreeNode*> nodes = {root};
        while (!nodes.empty()) {
            TreeNode* node = nodes.back();
            nodes.pop_back();
            if (node == nullptr) continue;
            if (node->left != nullptr) {
                vector<int> left = under(node->left);
                if (*max_element(left.begin(), left.end()) >= node->val) return false;
            }
            if (node->right != nullptr) {
                vector<int> right = under(node->right);
                if (*min_element(right.begin(), right.end()) <= node->val) return false;
            }
            nodes.push_back(node->left);
            nodes.push_back(node->right);
        }
        return true;
    }
};
