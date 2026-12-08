#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAncestorDiff(TreeNode* root) {
        int best = 0;
        // Parallel stacks: a node, and the smallest and largest value on the path above it, counting the node itself.
        vector<TreeNode*> nodes{root};
        vector<int> lows{root->val}, highs{root->val};
        while (!nodes.empty()) {
            TreeNode* node = nodes.back();
            int low = lows.back(), high = highs.back();
            nodes.pop_back();
            lows.pop_back();
            highs.pop_back();
            best = max(best, max(node->val - low, high - node->val));
            int nlow = min(low, node->val), nhigh = max(high, node->val);
            if (node->left) {
                nodes.push_back(node->left);
                lows.push_back(nlow);
                highs.push_back(nhigh);
            }
            if (node->right) {
                nodes.push_back(node->right);
                lows.push_back(nlow);
                highs.push_back(nhigh);
            }
        }
        return best;
    }
};
