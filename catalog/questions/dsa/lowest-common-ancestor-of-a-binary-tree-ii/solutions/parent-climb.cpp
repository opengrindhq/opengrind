#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> lowestCommonAncestor(TreeNode* root, int p, int q) {
        // One pass records each node's parent. Values are distinct, so a value identifies its node.
        unordered_map<int, int> parent;
        unordered_set<int> present = {root->val};
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            for (TreeNode* child : {node->left, node->right}) {
                if (child) {
                    parent[child->val] = node->val;
                    present.insert(child->val);
                    stack.push_back(child);
                }
            }
        }
        if (!present.count(p) || !present.count(q)) return {};

        // Collect p and each of its ancestors, then climb from q until we reach that set.
        unordered_set<int> ancestors = {p};
        int above = p;
        while (parent.count(above)) {
            above = parent[above];
            ancestors.insert(above);
        }
        int candidate = q;
        while (!ancestors.count(candidate)) candidate = parent[candidate];
        return {candidate};
    }
};
