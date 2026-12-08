#include <algorithm>
using namespace std;

class Solution {
public:
    int bstDistance(TreeNode* root, int node1, int node2) {
        int low = min(node1, node2), high = max(node1, node2);
        TreeNode* split = root;
        while (!(low <= split->val && split->val <= high)) {
            split = split->val > high ? split->left : split->right;
        }
        int total = 0;
        for (int key : {low, high}) {
            TreeNode* cur = split;
            while (cur->val != key) {
                cur = key < cur->val ? cur->left : cur->right;
                total++;
            }
        }
        return total;
    }
};
