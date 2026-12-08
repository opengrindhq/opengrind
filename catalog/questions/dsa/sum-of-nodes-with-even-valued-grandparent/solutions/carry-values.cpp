#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int sumEvenGrandparent(TreeNode* root) {
        int total = 0;
        vector<tuple<TreeNode*, int, int>> stack;
        stack.push_back(make_tuple(root, 1, 1));
        while (!stack.empty()) {
            tuple<TreeNode*, int, int> top = stack.back();
            stack.pop_back();
            TreeNode* node = get<0>(top);
            int parent = get<1>(top);
            int grand = get<2>(top);
            if (node == nullptr) continue;
            if (grand % 2 == 0) total += node->val;
            stack.push_back(make_tuple(node->left, node->val, parent));
            stack.push_back(make_tuple(node->right, node->val, parent));
        }
        return total;
    }
};
