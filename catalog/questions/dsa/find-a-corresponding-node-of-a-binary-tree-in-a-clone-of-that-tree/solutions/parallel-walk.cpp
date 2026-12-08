#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* getTargetCopy(TreeNode* original, TreeNode* cloned, TreeNode* target) {
        vector<pair<TreeNode*, TreeNode*>> stack{{original, cloned}};
        while (!stack.empty()) {
            auto [a, b] = stack.back();
            stack.pop_back();
            if (!a) continue;
            if (a == target) return b;
            stack.push_back({a->left, b->left});
            stack.push_back({a->right, b->right});
        }
        return nullptr;
    }
};
