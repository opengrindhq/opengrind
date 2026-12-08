#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int kthLargestPerfectSubtree(TreeNode* root, int k) {
        // Breadth-first order puts every parent before its children, so reading it backwards handles children first.
        vector<TreeNode*> order = {root};
        for (size_t i = 0; i < order.size(); i++) {
            if (order[i]->left) order.push_back(order[i]->left);
            if (order[i]->right) order.push_back(order[i]->right);
        }
        unordered_map<TreeNode*, int> height;  // height of the subtree if it is perfect, else -1
        vector<int> sizes;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            int h = -1;
            if (!node->left && !node->right) {
                h = 0;
            } else if (node->left && node->right && height[node->left] >= 0 &&
                       height[node->left] == height[node->right]) {
                h = height[node->left] + 1;
            }
            height[node] = h;
            if (h >= 0) sizes.push_back((1 << (h + 1)) - 1);
        }
        sort(sizes.rbegin(), sizes.rend());
        return k <= (int)sizes.size() ? sizes[k - 1] : -1;
    }
};
