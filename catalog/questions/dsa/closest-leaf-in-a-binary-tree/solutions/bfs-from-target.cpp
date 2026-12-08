#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findClosestLeaf(TreeNode* root, int k) {
        // Link each node to its parent, so the search can go up as well as down.
        unordered_map<TreeNode*, TreeNode*> parent;
        TreeNode* target = nullptr;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->val == k) target = node;
            for (TreeNode* child : {node->left, node->right}) {
                if (child) {
                    parent[child] = node;
                    stack.push_back(child);
                }
            }
        }
        unordered_set<TreeNode*> seen{target};
        vector<TreeNode*> level{target};
        while (true) {
            int best = -1;
            for (TreeNode* node : level) {
                if (!node->left && !node->right && (best == -1 || node->val < best)) best = node->val;
            }
            if (best != -1) return best;
            vector<TreeNode*> next;
            for (TreeNode* node : level) {
                TreeNode* up = parent.count(node) ? parent[node] : nullptr;
                for (TreeNode* near : {node->left, node->right, up}) {
                    if (near && seen.insert(near).second) next.push_back(near);
                }
            }
            level = next;
        }
    }
};
