#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* recoverFromPreorder(string traversal) {
        TreeNode* root = nullptr;
        // path[d] is the latest node written at depth d.
        vector<TreeNode*> path;
        size_t i = 0;
        while (i < traversal.size()) {
            int depth = 0;
            while (traversal[i] == '-') {
                depth++;
                i++;
            }
            int value = 0;
            while (i < traversal.size() && isdigit(traversal[i])) {
                value = value * 10 + (traversal[i] - '0');
                i++;
            }
            TreeNode* node = new TreeNode(value);
            // Cut the path back to this node's depth: its parent is then last.
            while ((int)path.size() > depth) {
                path.pop_back();
            }
            if (path.empty()) {
                root = node;
            } else {
                TreeNode* parent = path.back();
                if (parent->left == nullptr) {
                    parent->left = node;
                } else {
                    parent->right = node;
                }
            }
            path.push_back(node);
        }
        return root;
    }
};
