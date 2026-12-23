#include <algorithm>
#include <climits>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int goodNodes(TreeNode* root) {
        if (root == nullptr) {
            return 0;
        }
        int count = 0;
        // Each entry pairs a node with the largest value on the path above it. Nothing is above the root.
        vector<pair<TreeNode*, int>> stack;
        stack.push_back(make_pair(root, INT_MIN));
        while (!stack.empty()) {
            pair<TreeNode*, int> top = stack.back();
            stack.pop_back();
            TreeNode* node = top.first;
            int above = top.second;
            if (node->val >= above) {
                count++;
            }
            // The largest value above each child: this node is on its path now too.
            int best = max(above, node->val);
            if (node->left != nullptr) {
                stack.push_back(make_pair(node->left, best));
            }
            if (node->right != nullptr) {
                stack.push_back(make_pair(node->right, best));
            }
        }
        return count;
    }
};
