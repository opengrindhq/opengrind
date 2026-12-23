#include <cctype>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* recoverFromPreorder(string traversal) {
        // Read every node first as (depth, value), in the order they were written.
        vector<pair<int, int>> entries;
        size_t i = 0;
        while (i < traversal.size()) {
            int depth = 0;
            while (traversal[i] == '-') {
                depth++;
                i++;
            }
            int value = 0;
            while (i < traversal.size() && isdigit(traversal[i])) {
                value = value * 10 + (traversal[i] - '0');
                i++;
            }
            entries.push_back({depth, value});
        }

        vector<TreeNode*> nodes;
        for (auto& entry : entries) {
            nodes.push_back(new TreeNode(entry.second));
        }
        // Node 0 is the root. Every later node hangs from an earlier one.
        for (int k = 1; k < (int)entries.size(); k++) {
            int depth = entries[k].first;
            // The parent is the nearest earlier node exactly one level up.
            int j = k - 1;
            while (entries[j].first != depth - 1) {
                j--;
            }
            TreeNode* node = nodes[k];
            TreeNode* parent = nodes[j];
            if (parent->left == nullptr) {
                parent->left = node;
            } else {
                parent->right = node;
            }
        }
        return nodes[0];
    }
};
