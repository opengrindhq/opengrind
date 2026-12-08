#include <functional>
#include <queue>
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
        // A min-heap: its top is the smallest of the k largest totals seen so far.
        priority_queue<long long, vector<long long>, greater<long long>> top;
        for (long long total : totals) {
            if ((int)top.size() < k) {
                top.push(total);
            } else if (total > top.top()) {
                top.pop();
                top.push(total);
            }
        }
        return top.top();
    }
};
