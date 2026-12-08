#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int amountOfTime(TreeNode* root, int start) {
        // Link every node to its parent and its children, in both directions.
        unordered_map<int, vector<int>> adj;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            for (TreeNode* child : {node->left, node->right}) {
                if (child) {
                    adj[node->val].push_back(child->val);
                    adj[child->val].push_back(node->val);
                    stack.push_back(child);
                }
            }
        }

        // Spread from the start one ring at a time. The last ring reached is the answer.
        unordered_map<int, int> dist;
        dist[start] = 0;
        vector<int> queue = {start};
        int best = 0;
        for (size_t head = 0; head < queue.size(); head++) {
            int v = queue[head];
            for (int w : adj[v]) {
                if (!dist.count(w)) {
                    dist[w] = dist[v] + 1;
                    best = max(best, dist[w]);
                    queue.push_back(w);
                }
            }
        }
        return best;
    }
};
