#include <algorithm>
#include <stack>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findMode(TreeNode* root) {
        unordered_map<int, int> counts;
        stack<TreeNode*> stack;
        stack.push(root);
        while (!stack.empty()) {
            TreeNode* node = stack.top();
            stack.pop();
            if (node == nullptr) {
                continue;
            }
            int value = node->val;
            int count = counts[value] + 1;
            counts[value] = count;
            stack.push(node->left);
            stack.push(node->right);
        }
        int best = 0;
        for (const auto& [value, count] : counts) {
            best = max(best, count);
        }
        vector<int> modes;
        for (const auto& [value, count] : counts) {
            if (count == best) {
                modes.push_back(value);
            }
        }
        return modes;
    }
};
