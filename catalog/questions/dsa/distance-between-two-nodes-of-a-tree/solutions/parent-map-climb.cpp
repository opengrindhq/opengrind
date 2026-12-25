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
        // Climb from a to the root. Mark every node with its number of steps from a.
        unordered_map<TreeNode*, int> stepsFromA;
        int stepsA = 0;
        for (TreeNode* climbA = nodeA; climbA != nullptr; climbA = parent[climbA]) {
            stepsFromA[climbA] = stepsA++;
        }
        // Climb from b to the first marked node: the meeting point.
        TreeNode* climbB = nodeB;
        int stepsB = 0;
        while (stepsFromA.count(climbB) == 0) {
            stepsB++;
            climbB = parent[climbB];
        }
        return stepsFromA[climbB] + stepsB;
    }
};
