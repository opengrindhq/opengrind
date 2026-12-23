#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int pathSum(TreeNode* root, int targetSum) {
        if (root == nullptr) {
            return 0;
        }
        unordered_map<TreeNode*, TreeNode*> parent;
        parent[root] = nullptr;
        vector<TreeNode*> order = {root};
        for (size_t i = 0; i < order.size(); i++) {
            TreeNode* node = order[i];
            for (TreeNode* child : {node->left, node->right}) {
                if (child != nullptr) {
                    parent[child] = node;
                    order.push_back(child);
                }
            }
        }
        int found = 0;
        for (TreeNode* end : order) {
            vector<TreeNode*> starts;  // every node a path ending here can start at
            vector<long long> sums;    // the sum of the path from each of them
            for (TreeNode* start = end; start != nullptr; start = parent[start]) {
                // Add the values from end up to start again each time, instead of reusing a total.
                long long total = end->val;
                for (TreeNode* node = end; node != start;) {
                    node = parent[node];
                    total += node->val;
                }
                starts.push_back(start);
                sums.push_back(total);
                if (total == targetSum) {
                    found++;
                }
            }
        }
        return found;
    }
};
