#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int lowestCommonAncestor(TreeNode* root, vector<int>& nodes) {
        unordered_set<int> targets(nodes.begin(), nodes.end());
        vector<TreeNode*> order = {root};
        for (size_t i = 0; i < order.size(); i++) {
            if (order[i]->left) order.push_back(order[i]->left);
            if (order[i]->right) order.push_back(order[i]->right);
        }
        unordered_map<int, int> count;
        bool found = false;
        int answer = 0;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            int total = targets.count(node->val) ? 1 : 0;
            if (node->left) total += count[node->left->val];
            if (node->right) total += count[node->right->val];
            count[node->val] = total;
            if (!found && total == (int)targets.size()) {
                found = true;
                answer = node->val;
            }
        }
        return answer;
    }
};
