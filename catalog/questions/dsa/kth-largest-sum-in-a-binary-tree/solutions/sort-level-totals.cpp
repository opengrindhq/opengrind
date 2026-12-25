#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    long long kthLargestLevelSum(TreeNode* root, int k) {
        vector<long long> totals;
        vector<TreeNode*> level{root};
        while (!level.empty()) {
            long long total = 0;
            vector<TreeNode*> next;
            for (TreeNode* node : level) {
                total += node->val;
                if (node->left) next.push_back(node->left);
                if (node->right) next.push_back(node->right);
            }
            totals.push_back(total);
            level = next;
        }
        if ((int)totals.size() < k) return -1;
        sort(totals.begin(), totals.end(), greater<long long>()); // largest first
        return totals[k - 1];
    }
};
