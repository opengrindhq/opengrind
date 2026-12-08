#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestKValues(TreeNode* root, int target, int k) {
        // An iterative in-order walk gives the values in sorted order.
        vector<int> values;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (!stack.empty() || node) {
            while (node) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            values.push_back(node->val);
            node = node->right;
        }

        // The k nearest values are one run of k neighbours in the sorted list. Find where that run starts.
        int lo = 0, hi = (int)values.size() - k;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (abs(target - values[mid]) > abs(values[mid + k] - target)) lo = mid + 1;
            else hi = mid;
        }
        return vector<int>(values.begin() + lo, values.begin() + lo + k);
    }
};
