#include <map>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> diagonalTraversal(TreeNode* root) {
        vector<int> result;
        if (root == nullptr) return result;
        map<int, vector<int>> buckets;
        queue<pair<TreeNode*, int>> pending;
        pending.push(make_pair(root, 0));
        while (!pending.empty()) {
            pair<TreeNode*, int> current = pending.front();
            pending.pop();
            TreeNode* node = current.first;
            int diagonal = current.second;
            buckets[diagonal].push_back(node->val);
            if (node->left != nullptr) pending.push(make_pair(node->left, diagonal + 1));
            if (node->right != nullptr) pending.push(make_pair(node->right, diagonal));
        }
        for (auto& entry : buckets)
            result.insert(result.end(), entry.second.begin(), entry.second.end());
        return result;
    }
};
