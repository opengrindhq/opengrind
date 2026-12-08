#include <algorithm>
#include <array>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> verticalTraversal(TreeNode* root) {
        vector<vector<int>> result;
        if (root == nullptr) {
            return result;
        }
        vector<array<int, 3>> records;  // column, row, value
        vector<pair<TreeNode*, array<int, 2>>> stack = {{root, {0, 0}}};
        while (!stack.empty()) {
            TreeNode* node = stack.back().first;
            int col = stack.back().second[0];
            int row = stack.back().second[1];
            stack.pop_back();
            records.push_back({col, row, node->val});
            if (node->left != nullptr) {
                stack.push_back({node->left, {col - 1, row + 1}});
            }
            if (node->right != nullptr) {
                stack.push_back({node->right, {col + 1, row + 1}});
            }
        }
        sort(records.begin(), records.end());
        int current = 0;
        for (const array<int, 3>& record : records) {
            if (result.empty() || record[0] != current) {
                result.push_back({});
                current = record[0];
            }
            result.back().push_back(record[2]);
        }
        return result;
    }
};
