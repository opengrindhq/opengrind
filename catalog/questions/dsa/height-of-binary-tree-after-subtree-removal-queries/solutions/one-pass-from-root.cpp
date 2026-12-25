#include <algorithm>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> treeQueries(TreeNode* root, vector<int>& queries) {
        // Parents come before children in this order.
        vector<TreeNode*> order;
        unordered_map<TreeNode*, int> depth, height, best;
        unordered_map<int, TreeNode*> byValue;
        queue<TreeNode*> q;
        depth[root] = 0;
        q.push(root);
        while (!q.empty()) {
            TreeNode* node = q.front();
            q.pop();
            order.push_back(node);
            byValue[node->val] = node;
            for (TreeNode* child : {node->left, node->right}) {
                if (child) {
                    depth[child] = depth[node] + 1;
                    q.push(child);
                }
            }
        }
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            int h = 0;
            for (TreeNode* child : {node->left, node->right})
                if (child) h = max(h, height[child] + 1);
            height[node] = h;
        }
        // best[node]: the greatest depth still in the tree once the subtree of `node` is removed.
        best[root] = -1;
        for (TreeNode* node : order) {
            int d = depth[node];
            int above = best[node];  // what stays when `node` itself goes also stays when only a child goes
            for (int side = 0; side < 2; side++) {
                TreeNode* child = side == 0 ? node->left : node->right;
                TreeNode* other = side == 0 ? node->right : node->left;
                if (!child) continue;
                int h = other ? height[other] : -1;  // no other side: only `node` itself is left
                int via = d + 1 + h;
                int kept = max(above, via);
                best[child] = kept;
            }
        }
        vector<int> answer;
        for (int x : queries) answer.push_back(best[byValue[x]]);
        return answer;
    }
};
