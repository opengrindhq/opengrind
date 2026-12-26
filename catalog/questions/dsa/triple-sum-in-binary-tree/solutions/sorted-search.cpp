#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasTripleSum(TreeNode* root, int x) {
        vector<int> values;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node == nullptr) continue;
            values.push_back(node->val);
            stack.push_back(node->left);
            stack.push_back(node->right);
        }
        sort(values.begin(), values.end());
        int n = values.size();
        for (int i = 0; i + 2 < n; i++) {
            int low = i + 1, high = n - 1;
            int target = x - values[i];
            while (low < high) {
                int pair = values[low] + values[high];
                if (pair == target) return true;
                if (pair < target) low++;
                else high--;
            }
        }
        return false;
    }
};
