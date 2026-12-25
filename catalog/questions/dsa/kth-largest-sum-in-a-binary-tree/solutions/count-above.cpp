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
        for (long long t : totals) {
            int bigger = 0, at_least = 0;
            for (long long u : totals) {
                if (u > t) bigger++;
                if (u >= t) at_least++;
            }
            // The totals equal to t fill the places after bigger, up to at_least.
            if (bigger < k && k <= at_least) return t;
        }
        return -1;
    }
};
