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
            TreeNode* current = stack.back();
            stack.pop_back();
            if (current->val == k) target = current;
            for (TreeNode* child : {current->left, current->right}) {
                if (child) {
                    parent[child] = current;
                    stack.push_back(child);
                }
            }
        }
        unordered_set<TreeNode*> seen{target};
        vector<TreeNode*> ring{target};
        int edges = 0; // from the target to every node on this ring
        while (true) {
            int best = -1;
            for (TreeNode* node : ring) {
                if (!node->left && !node->right && (best == -1 || node->val < best)) best = node->val;
            }
            if (best != -1) return best;
            vector<TreeNode*> outer;
            for (TreeNode* node : ring) {
                TreeNode* up = parent.count(node) ? parent[node] : nullptr;
                for (TreeNode* near : {node->left, node->right, up}) {
                    if (near && seen.insert(near).second) outer.push_back(near);
                }
            }
            ring = outer;
            edges++;
        }
    }
};
