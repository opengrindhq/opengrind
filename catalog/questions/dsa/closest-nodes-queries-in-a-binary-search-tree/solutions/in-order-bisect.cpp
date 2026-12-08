#include <algorithm>
#include <iterator>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> closestNodes(TreeNode* root, vector<int>& queries) {
        vector<int> values;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (node != nullptr || !stack.empty()) {
            while (node != nullptr) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            values.push_back(node->val);
            node = node->right;
        }
        vector<vector<int>> answer;
        for (int q : queries) {
            auto above = upper_bound(values.begin(), values.end(), q);
            int lower = above == values.begin() ? -1 : *prev(above);
            auto atLeast = lower_bound(values.begin(), values.end(), q);
            int upper = atLeast == values.end() ? -1 : *atLeast;
            answer.push_back({lower, upper});
        }
        return answer;
    }
};
