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
        int n = values.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int total = values[i] + values[j] + values[k];
                    if (total == x) return true;
                }
            }
        }
        return false;
    }
};
