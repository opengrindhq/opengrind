#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int amountOfTime(TreeNode* root, int start) {
        // Link every node to its parent and its children, in both directions.
        unordered_map<int, vector<int>> neighbours;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            for (TreeNode* child : {node->left, node->right}) {
                if (child) {
                    neighbours[node->val].push_back(child->val);
                    neighbours[child->val].push_back(node->val);
                    stack.push_back(child);
                }
            }
        }

        // Spread from the start, in the order nodes fall ill. The latest minute is the answer.
        unordered_map<int, int> dist;
        dist[start] = 0;
        vector<int> queue = {start};
        int best = 0;
        for (size_t head = 0; head < queue.size(); head++) {
            int v = queue[head];
            int minute = dist[v];
            int later = minute + 1;  // when the healthy neighbours of v fall ill
            const vector<int>& near = neighbours[v];
            for (int w : near) {
                if (!dist.count(w)) {
                    dist[w] = later;
                    best = max(best, later);
                    queue.push_back(w);
                }
            }
        }
        return best;
    }
};
