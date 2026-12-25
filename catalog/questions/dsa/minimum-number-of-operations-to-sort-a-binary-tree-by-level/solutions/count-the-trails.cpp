#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(TreeNode* root) {
        int total = 0;
        vector<TreeNode*> below{root};
        while (!below.empty()) {
            vector<TreeNode*> level = below;
            below.clear();
            vector<int> values;
            for (TreeNode* node : level) {
                values.push_back(node->val);
                if (node->left) below.push_back(node->left);
                if (node->right) below.push_back(node->right);
            }
            int m = values.size();
            // The value position i needs sits at position arrows[i].
            vector<int> arrows(m);
            for (int i = 0; i < m; i++) arrows[i] = i;
            sort(arrows.begin(), arrows.end(), [&](int a, int b) { return values[a] < values[b]; });
            vector<bool> seen(m, false);
            for (int start = 0; start < m; start++) {
                int length = 0;
                int i = start;
                while (!seen[i]) {
                    seen[i] = true;
                    i = arrows[i];
                    length++;
                }
                int swaps = max(length - 1, 0);  // a loop already counted has length 0 here
                total += swaps;
            }
        }
        return total;
    }
};
