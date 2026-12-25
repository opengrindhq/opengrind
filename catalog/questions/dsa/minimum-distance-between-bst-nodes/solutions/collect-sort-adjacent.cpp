#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minDiffInBST(TreeNode* root) {
        vector<int> values;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            values.push_back(node->val);
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        sort(values.begin(), values.end());
        int best = INT_MAX;
        for (int i = 1; i < (int)values.size(); i++) {
            int smaller = values[i - 1];
            int larger = values[i];
            int gap = larger - smaller;
            best = min(best, gap);
        }
        return best;
    }
};
