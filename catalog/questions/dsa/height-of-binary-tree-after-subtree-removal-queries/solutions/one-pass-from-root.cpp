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
        best[root] = -1;
        for (TreeNode* node : order) {
            for (int side = 0; side < 2; side++) {
                TreeNode* child = side == 0 ? node->left : node->right;
                TreeNode* other = side == 0 ? node->right : node->left;
                if (!child) continue;
                int via = depth[node];
                if (other) via = max(via, depth[node] + 1 + height[other]);
                best[child] = max(best[node], via);
            }
        }
        vector<int> answer;
        for (int x : queries) answer.push_back(best[byValue[x]]);
        return answer;
    }
};
