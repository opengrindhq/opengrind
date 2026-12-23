#include <algorithm>
#include <cstdlib>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestKValues(TreeNode* root, int target, int k) {
        // How far each value is from the target.
        unordered_map<int, int> gaps;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            int gap = abs(node->val - target);
            gaps[node->val] = gap;
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        // Nearest value first.
        vector<int> ordered;
        for (auto& entry : gaps) ordered.push_back(entry.first);
        sort(ordered.begin(), ordered.end(), [&](int a, int b) { return gaps[a] < gaps[b]; });
        return vector<int>(ordered.begin(), ordered.begin() + k);
    }
};
