#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int mirrorProductSum(TreeNode* root) {
        const long long MOD = 1000000007LL;
        if (!root) return 0;
        long long total = (long long)root->val * root->val % MOD;
        vector<pair<TreeNode*, TreeNode*>> pairs;
        if (root->left && root->right) pairs.push_back(make_pair(root->left, root->right));
        while (!pairs.empty()) {
            pair<TreeNode*, TreeNode*> cur = pairs.back();
            pairs.pop_back();
            TreeNode* a = cur.first;
            TreeNode* b = cur.second;
            long long product = (long long)a->val * b->val;
            total = (total + 2 * product) % MOD;
            if (a->left && b->right) pairs.push_back(make_pair(a->left, b->right));
            if (a->right && b->left) pairs.push_back(make_pair(a->right, b->left));
        }
        return (int)total;
    }
};
