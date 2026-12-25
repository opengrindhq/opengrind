#include <algorithm>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> treeQueries(TreeNode* root, vector<int>& queries) {
        vector<TreeNode*> order;
        unordered_map<TreeNode*, TreeNode*> parent;
        unordered_map<TreeNode*, int> depth, height;
        unordered_map<int, TreeNode*> byValue;
        queue<TreeNode*> waiting;
        parent[root] = nullptr;
        depth[root] = 0;
        waiting.push(root);
        while (!waiting.empty()) {
            TreeNode* node = waiting.front();
            waiting.pop();
            order.push_back(node);
            byValue[node->val] = node;
            for (TreeNode* child : {node->left, node->right}) {
                if (child) {
                    parent[child] = node;
                    depth[child] = depth[node] + 1;
                    waiting.push(child);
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
        vector<int> answers;
        for (int q : queries) {
            // Walk from the removed node up to the root, taking the best branch at each ancestor.
            TreeNode* child = byValue[q];
            TreeNode* x = parent[child];
            int best = -1;
            while (x) {
                TreeNode* other = x->left == child ? x->right : x->left;
                int d = depth[x];
                int h = other ? height[other] : -1;  // no other side: only x itself is left
                int via = d + 1 + h;
                best = max(best, via);
                child = x;
                x = parent[x];
            }
            answers.push_back(best);
        }
        return answers;
    }
};
