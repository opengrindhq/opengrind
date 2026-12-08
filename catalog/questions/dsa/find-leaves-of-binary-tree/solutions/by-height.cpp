#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<vector<int>> groups;

    int height(TreeNode* node) {
        if (node == nullptr) return -1;
        int h = max(height(node->left), height(node->right)) + 1;
        if (h == (int)groups.size()) groups.push_back({});
        groups[h].push_back(node->val);
        return h;
    }

public:
    vector<vector<int>> findLeaves(TreeNode* root) {
        groups.clear();
        height(root);
        return groups;
    }
};
