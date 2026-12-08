#include <queue>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int distanceBetweenNodes(TreeNode* root, int a, int b) {
        unordered_map<TreeNode*, TreeNode*> parent;
        queue<TreeNode*> pending;
        parent[root] = nullptr;
        pending.push(root);
        TreeNode* nodeA = nullptr;
        TreeNode* nodeB = nullptr;
        while (!pending.empty()) {
            TreeNode* node = pending.front();
            pending.pop();
            if (node->val == a) nodeA = node;
            if (node->val == b) nodeB = node;
            TreeNode* kids[2] = {node->left, node->right};
            for (TreeNode* child : kids) {
                if (child != nullptr) {
                    parent[child] = node;
                    pending.push(child);
                }
            }
        }
        // Every node on the way up from a, with its number of steps from a.
        unordered_map<TreeNode*, int> stepsFromA;
        int steps = 0;
        for (TreeNode* node = nodeA; node != nullptr; node = parent[node]) {
            stepsFromA[node] = steps++;
        }
        // Climb from b until the walk meets a node already on a's way up.
        TreeNode* node = nodeB;
        steps = 0;
        while (stepsFromA.count(node) == 0) {
            node = parent[node];
            steps++;
        }
        return steps + stepsFromA[node];
    }
};
