#include <map>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topView(TreeNode* root) {
        map<int, int> seen;  // column -> value of the first node met there
        queue<pair<TreeNode*, int>> q;
        q.push(make_pair(root, 0));
        while (!q.empty()) {
            pair<TreeNode*, int> cur = q.front();
            q.pop();
            TreeNode* node = cur.first;
            int col = cur.second;
            if (seen.find(col) == seen.end()) seen[col] = node->val;
            if (node->left) q.push(make_pair(node->left, col - 1));
            if (node->right) q.push(make_pair(node->right, col + 1));
        }
        vector<int> result;
        for (map<int, int>::iterator it = seen.begin(); it != seen.end(); ++it)
            result.push_back(it->second);
        return result;
    }
};
