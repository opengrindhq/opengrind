#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> closestNodes(TreeNode* root, vector<int>& queries) {
        vector<int> values;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            values.push_back(node->val);
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        vector<vector<int>> answer;
        for (int q : queries) {
            int lower = -1;
            int upper = -1;
            for (int v : values) {
                if (v <= q && (lower == -1 || v > lower)) lower = v;
                if (v >= q && (upper == -1 || v < upper)) upper = v;
            }
            answer.push_back({lower, upper});
        }
        return answer;
    }
};
