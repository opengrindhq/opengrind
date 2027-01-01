#include <vector>
using namespace std;

class Solution {
public:
    int countUniformDiagonals(TreeNode* root) {
        vector<TreeNode*> nodes;
        if (root) nodes.push_back(root);
        for (size_t i = 0; i < nodes.size(); i++) {
            TreeNode* node = nodes[i];
            if (node->left) nodes.push_back(node->left);
            if (node->right) nodes.push_back(node->right);
        }
        int count = 0;
        for (size_t i = 0; i < nodes.size(); i++) {
            TreeNode* start = nodes[i];
            // Look through the list for a node whose right child is this one.
            TreeNode* parent = nullptr;
            for (size_t j = 0; j < nodes.size() && !parent; j++) {
                if (nodes[j]->right == start) parent = nodes[j];
            }
            if (parent) continue;
            bool uniform = true;
            int length = 0;
            for (TreeNode* node = start; node; node = node->right) {
                length++;
                if (node->val != start->val) uniform = false;
            }
            if (uniform && length >= 2) count++;
        }
        return count;
    }
};
