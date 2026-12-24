#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAncestorDiff(TreeNode* root) {
        // For every node, compare it with every node below it.
        int best = 0;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* top = stack.back();
            stack.pop_back();
            vector<TreeNode*> below{top->left, top->right};
            while (!below.empty()) {
                TreeNode* node = below.back();
                below.pop_back();
                if (node) {
                    int gap = abs(top->val - node->val);
                    best = max(best, gap);
                    below.push_back(node->left);
                    below.push_back(node->right);
                }
            }
            if (top->left) stack.push_back(top->left);
            if (top->right) stack.push_back(top->right);
        }
        return best;
    }
};
