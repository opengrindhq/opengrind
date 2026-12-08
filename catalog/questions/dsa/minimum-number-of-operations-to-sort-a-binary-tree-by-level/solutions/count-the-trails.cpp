#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(TreeNode* root) {
        int total = 0;
        vector<TreeNode*> level{root};
        while (!level.empty()) {
            vector<int> values;
            vector<TreeNode*> next;
            for (TreeNode* node : level) {
                values.push_back(node->val);
                if (node->left) next.push_back(node->left);
                if (node->right) next.push_back(node->right);
            }
            total += swapsForLevel(values);
            level = next;
        }
        return total;
    }

private:
    // rank[j] is the position holding the value that belongs at position j.
    int swapsForLevel(const vector<int>& values) {
        int m = values.size();
        vector<int> rank(m);
        for (int i = 0; i < m; i++) rank[i] = i;
        sort(rank.begin(), rank.end(), [&](int a, int b) { return values[a] < values[b]; });
        vector<bool> seen(m, false);
        int swaps = 0;
        for (int start = 0; start < m; start++) {
            int length = 0;
            int i = start;
            while (!seen[i]) {
                seen[i] = true;
                i = rank[i];
                length++;
            }
            if (length > 0) swaps += length - 1;
        }
        return swaps;
    }
};
