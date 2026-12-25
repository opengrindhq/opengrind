#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    vector<int> subtreeValues(TreeNode* top) {
        vector<int> values;
        vector<TreeNode*> stack = {top};
        while (!stack.empty()) {
            TreeNode* current = stack.back();
            stack.pop_back();
            values.push_back(current->val);
            if (current->left) stack.push_back(current->left);
            if (current->right) stack.push_back(current->right);
        }
        return values;
    }

public:
    vector<int> findFrequentTreeSum(TreeNode* root) {
        unordered_map<int, int> counts;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            vector<int> walked = subtreeValues(node);  // the whole subtree, read again for every node above it too
            int total = 0;
            for (int value : walked) total += value;
            int count = counts[total] + 1;
            counts[total] = count;
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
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
