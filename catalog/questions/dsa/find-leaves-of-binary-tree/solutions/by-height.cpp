#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<vector<int>> groups;

    int height(TreeNode* node) {
        // A missing child is one below a leaf, so a leaf comes out at 0.
        if (node == nullptr) return -1;
        // Two lines, not two arguments of max: C++ may work out arguments in either order.
        int left = height(node->left);
        int right = height(node->right);
        // h: how many rounds pass before this node is a leaf.
        int h = max(left, right) + 1;
        if (h == (int)groups.size()) {
            groups.push_back({node->val});
        } else {
            groups[h].push_back(node->val);
        }
        return h;
    }

public:
    vector<vector<int>> findLeaves(TreeNode* root) {
        groups.clear();
        height(root);
        return groups;
    }
};
