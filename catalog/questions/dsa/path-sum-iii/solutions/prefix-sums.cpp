#include <functional>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int pathSum(TreeNode* root, int targetSum) {
        // counts[t] is how many times running total t occurs above the current node. The 0 is the total above the root.
        unordered_map<long long, int> counts;
        counts[0] = 1;
        int found = 0;
        function<void(TreeNode*, long long)> visit = [&](TreeNode* node, long long above) {
            if (node == nullptr) {
                return;
            }
            long long total = above + node->val;
            long long need = total - targetSum;  // a path ending here matches if the total above its start is this
            auto entry = counts.find(need);
            int hits = entry == counts.end() ? 0 : entry->second;
            found += hits;
            counts[total]++;
            visit(node->left, total);
            visit(node->right, total);
            counts[total]--;  // no node still to come is below this one
        };
        visit(root, 0);
        return found;
    }
};
