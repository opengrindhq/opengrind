#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findFrequentTreeSum(TreeNode* root) {
        vector<TreeNode*> order;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        unordered_map<TreeNode*, int> totalOf;
        unordered_map<int, int> counts;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            int left = node->left ? totalOf[node->left] : 0;
            int right = node->right ? totalOf[node->right] : 0;
            int total = node->val + left + right;
            totalOf[node] = total;
            int count = counts[total] + 1;
            counts[total] = count;
        }
        int best = 0;
        for (auto& entry : counts) best = max(best, entry.second);
        vector<int> result;
        for (auto& entry : counts) {
            if (entry.second == best) result.push_back(entry.first);
        }
        return result;
    }
};
