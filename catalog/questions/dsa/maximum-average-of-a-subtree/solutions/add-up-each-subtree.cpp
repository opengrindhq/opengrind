#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double maxAverage(TreeNode* root) {
        double best = -1e18;
        vector<TreeNode*> tops = {root};
        while (!tops.empty()) {
            TreeNode* top = tops.back();
            tops.pop_back();
            // Add up the whole subtree under this top, from nothing.
            long long total = 0;
            int count = 0;
            vector<TreeNode*> stack = {top};
            while (!stack.empty()) {
                TreeNode* node = stack.back();
                stack.pop_back();
                total += node->val;
                count++;
                if (node->left) stack.push_back(node->left);
                if (node->right) stack.push_back(node->right);
            }
            double average = (double)total / count;
            best = max(best, average);
            if (top->right) tops.push_back(top->right);
            if (top->left) tops.push_back(top->left);
        }
        return best;
    }
};
