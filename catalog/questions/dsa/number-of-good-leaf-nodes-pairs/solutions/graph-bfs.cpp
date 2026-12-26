#include <queue>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    unordered_map<TreeNode*, vector<TreeNode*>> adj;
    vector<TreeNode*> leaves;

    void build(TreeNode* node, TreeNode* parent) {
        if (!node) return;
        if (parent) {
            adj[node].push_back(parent);
            adj[parent].push_back(node);
        }
        if (!node->left && !node->right) leaves.push_back(node);
        build(node->left, node);
        build(node->right, node);
    }

public:
    int countPairs(TreeNode* root, int distance) {
        adj.clear();
        leaves.clear();
        build(root, nullptr);

        unordered_set<TreeNode*> leafSet(leaves.begin(), leaves.end());
        int total = 0;

        for (TreeNode* leaf : leaves) {
            // found: the other leaves at most distance links from this one.
            vector<TreeNode*> found;
            queue<pair<TreeNode*, int>> waiting;
            waiting.push({leaf, 0});
            unordered_set<TreeNode*> visited = {leaf};
            while (!waiting.empty()) {
                auto [curr, dist] = waiting.front();
                waiting.pop();
                if (dist > 0 && leafSet.count(curr)) found.push_back(curr);
                if (dist < distance) {
                    for (TreeNode* neighbor : adj[curr]) {
                        if (visited.insert(neighbor).second) waiting.push({neighbor, dist + 1});
                    }
                }
            }
            total += found.size();
        }

        // Each pair was found twice, once from each of its leaves.
        return total / 2;
    }
};
