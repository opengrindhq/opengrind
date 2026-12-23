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
        vector<array<int, 3>> nodes;  // column, row, value
        vector<pair<TreeNode*, array<int, 2>>> stack = {{root, {0, 0}}};
        int leftmost = 0;
        int rightmost = 0;
        while (!stack.empty()) {
            TreeNode* node = stack.back().first;
            int col = stack.back().second[0];
            int row = stack.back().second[1];
            stack.pop_back();
            nodes.push_back({col, row, node->val});
            leftmost = min(leftmost, col);
            rightmost = max(rightmost, col);
            if (node->left != nullptr) {
                stack.push_back({node->left, {col - 1, row + 1}});
            }
            if (node->right != nullptr) {
                stack.push_back({node->right, {col + 1, row + 1}});
            }
        }
        for (int column = leftmost; column <= rightmost; column++) {
            vector<pair<int, int>> found;  // row, value
            for (const array<int, 3>& entry : nodes) {
                if (entry[0] == column) {
                    found.push_back({entry[1], entry[2]});
                }
            }
            sort(found.begin(), found.end());
            vector<int> values;
            for (const pair<int, int>& entry : found) {
                values.push_back(entry.second);
            }
            result.push_back(values);
        }
        return result;
    }
};
