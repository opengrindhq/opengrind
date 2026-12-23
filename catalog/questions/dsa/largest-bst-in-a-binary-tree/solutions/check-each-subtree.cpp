#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestBstSize(TreeNode* root) {
        vector<TreeNode*> nodes;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (!node) continue;
            nodes.push_back(node);
            stack.push_back(node->left);
            stack.push_back(node->right);
        }
        int best = 0;
        for (TreeNode* top : nodes) {
            // In-order values of this subtree; a search tree gives strictly increasing values.
            vector<int> values;
            vector<TreeNode*> path;
            TreeNode* cur = top;
            while (!path.empty() || cur) {
                while (cur) {
                    path.push_back(cur);
                    cur = cur->left;
                }
                cur = path.back();
                path.pop_back();
                values.push_back(cur->val);
                cur = cur->right;
            }
            bool rising = true;
            for (size_t i = 0; i + 1 < values.size(); i++) {
                if (values[i] >= values[i + 1]) rising = false;
            }
            if (rising) best = max(best, (int)values.size());
        }
        return best;
    }
};
