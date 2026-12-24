#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestUnivaluePath(TreeNode* root) {
        if (root == nullptr) {
            return 0;
        }
        unordered_map<TreeNode*, TreeNode*> parent;
        parent[root] = nullptr;
        vector<TreeNode*> nodes = {root};
        for (size_t i = 0; i < nodes.size(); i++) {
            TreeNode* node = nodes[i];
            for (TreeNode* child : {node->left, node->right}) {
                if (child != nullptr) {
                    parent[child] = node;
                    nodes.push_back(child);
                }
            }
        }
        int best = 0;
        for (TreeNode* a : nodes) {
            // Walk up from a, recording how many steps each ancestor is away.
            unordered_map<TreeNode*, int> up;
            TreeNode* x = a;
            for (int steps = 0; x != nullptr; steps++) {
                up[x] = steps;
                x = parent[x];
            }
            // row: the edges from a to every node b, or 0 when no equal-value path joins them.
            vector<int> row(nodes.size(), 0);
            for (size_t j = 0; j < nodes.size(); j++) {
                TreeNode* b = nodes[j];
                if (a == b || a->val != b->val) {
                    continue;
                }
                // Walk up from b until it reaches an ancestor of a: the meeting point.
                TreeNode* top = b;
                int downSteps = 0;
                while (up.count(top) == 0) {
                    top = parent[top];
                    downSteps++;
                }
                // Every node on both sides, meeting point included, must hold the same value.
                x = a;
                while (x != top && x->val == a->val) {
                    x = parent[x];
                }
                TreeNode* y = b;
                while (y != top && y->val == a->val) {
                    y = parent[y];
                }
                if (x == top && y == top && top->val == a->val) {
                    row[j] = up[top] + downSteps;
                    best = max(best, row[j]);
                }
            }
        }
        return best;
    }
};
