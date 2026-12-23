#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int widthOfBinaryTree(TreeNode* root) {
        long long best = 0;
        vector<pair<TreeNode*, long long>> row = {{root, 0}};
        while (!row.empty()) {
            long long first = row.front().second;
            long long last = row.back().second;
            long long width = last - first + 1;
            best = max(best, width);
            vector<pair<TreeNode*, long long>> nextRow;
            for (const auto& entry : row) {
                TreeNode* node = entry.first;
                long long rel = 2 * (entry.second - first);
                if (node->left != nullptr) nextRow.push_back({node->left, rel});
                if (node->right != nullptr) nextRow.push_back({node->right, rel + 1});
            }
            row.swap(nextRow);
        }
        return (int)best;
    }
};
