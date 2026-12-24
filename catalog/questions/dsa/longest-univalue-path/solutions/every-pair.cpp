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
            // row: the edges from a to every node b, or 0 when no equal-value path joins them.
            vector<int> row;
            for (TreeNode* b : nodes) {
                int edges = 0;
                if (a != b && a->val == b->val) {
                    // Walk up from a, recording how many steps each ancestor is away.
                    unordered_map<TreeNode*, int> up;
                    int steps = 0;
                    for (TreeNode* x = a; x != nullptr; x = parent[x]) {
                        up[x] = steps;
                        steps++;
                    }
                    // Walk up from b until it reaches an ancestor of a: the meeting point.
                    TreeNode* top = b;
                    int downSteps = 0;
                    while (up.count(top) == 0) {
                        top = parent[top];
                        downSteps++;
                    }
                    // Every node on both sides, meeting point included, must hold the same value.
                    bool ok = top->val == a->val;
                    for (TreeNode* start : {a, b}) {
                        for (TreeNode* x = start; x != top; x = parent[x]) {
                            if (x->val != a->val) {
                                ok = false;
                            }
                        }
                    }
                    if (ok) {
                        edges = up[top] + downSteps;
                    }
                }
                row.push_back(edges);
                best = max(best, edges);
            }
        }
        return best;
    }
};
