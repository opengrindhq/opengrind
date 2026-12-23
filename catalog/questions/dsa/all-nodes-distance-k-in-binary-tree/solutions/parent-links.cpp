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
            TreeNode* current = stack.back();
            stack.pop_back();
            for (TreeNode* child : {current->left, current->right}) {
                if (child) {
                    parent[child] = current;
                    stack.push_back(child);
                }
            }
        }

        unordered_set<TreeNode*> seen = {target};
        vector<TreeNode*> layer = {target};
        for (int steps = 1; steps <= k; steps++) {
            vector<TreeNode*> next;
            for (TreeNode* node : layer) {
                TreeNode* above = parent[node];
                for (TreeNode* near : {node->left, node->right, above}) {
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
