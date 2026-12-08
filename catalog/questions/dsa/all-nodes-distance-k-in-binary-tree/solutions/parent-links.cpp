#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distanceK(TreeNode* root, TreeNode* target, int k) {
        unordered_map<TreeNode*, TreeNode*> parent;
        parent[root] = nullptr;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            for (TreeNode* child : {node->left, node->right}) {
                if (child) {
                    parent[child] = node;
                    stack.push_back(child);
                }
            }
        }

        unordered_set<TreeNode*> seen = {target};
        vector<TreeNode*> layer = {target};
        for (int step = 0; step < k; step++) {
            vector<TreeNode*> next;
            for (TreeNode* node : layer) {
                for (TreeNode* near : {node->left, node->right, parent[node]}) {
                    if (near && !seen.count(near)) {
                        seen.insert(near);
                        next.push_back(near);
                    }
                }
            }
            layer = next;
        }

        vector<int> answer;
        for (TreeNode* node : layer) answer.push_back(node->val);
        return answer;
    }
};
