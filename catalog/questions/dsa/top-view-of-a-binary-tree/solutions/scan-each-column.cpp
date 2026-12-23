#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topView(TreeNode* root) {
        vector<pair<int, int>> order;  // (column, value) in level order
        queue<pair<TreeNode*, int>> q;
        q.push(make_pair(root, 0));
        int low = 0, high = 0;
        while (!q.empty()) {
            TreeNode* node = q.front().first;
            int col = q.front().second;
            q.pop();
            order.push_back(make_pair(col, node->val));
            low = min(low, col);
            high = max(high, col);
            if (node->left) q.push(make_pair(node->left, col - 1));
            if (node->right) q.push(make_pair(node->right, col + 1));
        }
        vector<int> result;
        for (int c = low; c <= high; c++) {
            // place counts the entries passed over before the first one in column c.
            for (size_t place = 0; place < order.size(); place++) {
                if (order[place].first == c) {
                    result.push_back(order[place].second);
                    break;
                }
            }
        }
        return result;
    }
};
