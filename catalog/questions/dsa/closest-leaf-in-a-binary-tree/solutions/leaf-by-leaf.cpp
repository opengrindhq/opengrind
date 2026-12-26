#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findClosestLeaf(TreeNode* root, int k) {
        // Build the neighbour lists once: each node's children and its parent.
        unordered_map<TreeNode*, vector<TreeNode*>> near;
        vector<TreeNode*> nodes;
        TreeNode* target = nullptr;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* current = stack.back();
            stack.pop_back();
            nodes.push_back(current);
            if (current->val == k) target = current;
            for (TreeNode* child : {current->left, current->right}) {
                if (child) {
                    near[current].push_back(child);
                    near[child].push_back(current);
                    stack.push_back(child);
                }
            }
        }
        int bestD = -1;
        int bestVal = -1;
        for (TreeNode* leaf : nodes) {
            if (leaf->left || leaf->right) continue;
            // Walk from this leaf and count the edges to the target.
            unordered_map<TreeNode*, int> dist{{leaf, 0}};
            vector<TreeNode*> queue{leaf};
            for (size_t head = 0; head < queue.size(); head++) {
                TreeNode* node = queue[head];
                int edges = dist[node];  // from this leaf to node
                if (node == target) break;
                for (TreeNode* nb : near[node]) {
                    if (!dist.count(nb)) {
                        dist[nb] = edges + 1;
                        queue.push_back(nb);
                    }
                }
            }
            int d = dist[target];
            if (bestD == -1 || d < bestD || (d == bestD && leaf->val < bestVal)) {
                bestD = d;
                bestVal = leaf->val;
            }
        }
        return bestVal;
    }
};
