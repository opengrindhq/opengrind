#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> treeQueries(TreeNode* root, vector<int>& queries) {
        vector<int> answers;
        for (int q : queries) {
            // Start over for every query: walk the tree, skipping the removed subtree.
            int deepest = 0;
            vector<pair<TreeNode*, int>> stack = {{root, 0}};
            while (!stack.empty()) {
                auto [node, d] = stack.back();
                stack.pop_back();
                if (node->val == q) continue;
                deepest = max(deepest, d);
                for (TreeNode* child : {node->left, node->right})
                    if (child) stack.push_back({child, d + 1});
            }
            answers.push_back(deepest);
        }
        return answers;
    }
};
