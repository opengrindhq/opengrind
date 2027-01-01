#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int mirrorProductSum(TreeNode* root) {
        const long long MOD = 1000000007LL;
        if (!root) return 0;
        long long total = 0;
        // Each node waits with the moves that reach it from the root.
        vector<pair<TreeNode*, string>> todo;
        todo.push_back(make_pair(root, string()));
        while (!todo.empty()) {
            TreeNode* node = todo.back().first;
            string path = todo.back().second;
            todo.pop_back();
            // Follow the same moves with left and right swapped.
            TreeNode* mirror = root;
            for (char move : path) {
                mirror = move == 'L' ? mirror->right : mirror->left;
            }
            long long product = (long long)node->val * mirror->val;
            total = (total + product) % MOD;
            if (node->right) todo.push_back(make_pair(node->right, path + "R"));
            if (node->left) todo.push_back(make_pair(node->left, path + "L"));
        }
        return (int)total;
    }
};
