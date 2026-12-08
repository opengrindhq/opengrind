#include <functional>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int pathSum(TreeNode* root, int targetSum) {
        unordered_map<long long, int> counts;
        counts[0] = 1;
        int found = 0;
        function<void(TreeNode*, long long)> visit = [&](TreeNode* node, long long above) {
            if (node == nullptr) {
                return;
            }
            long long total = above + node->val;
            auto hit = counts.find(total - targetSum);
            if (hit != counts.end()) {
                found += hit->second;
            }
            counts[total]++;
            visit(node->left, total);
            visit(node->right, total);
            counts[total]--;
        };
        visit(root, 0);
        return found;
    }
};
