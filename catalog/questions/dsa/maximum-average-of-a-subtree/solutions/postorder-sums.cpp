#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    double maxAverage(TreeNode* root) {
        vector<TreeNode*> order;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        unordered_map<TreeNode*, long long> sums;
        unordered_map<TreeNode*, int> sizes;
        double best = -1e18;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            long long total = node->val;
            int count = 1;
            if (node->left) {
                total += sums[node->left];
                count += sizes[node->left];
            }
            if (node->right) {
                total += sums[node->right];
                count += sizes[node->right];
            }
            sums[node] = total;
            sizes[node] = count;
            double average = (double)total / count;
            best = max(best, average);
        }
        return best;
    }
};
