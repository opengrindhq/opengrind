#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findCousins(TreeNode* root, int target) {
        // Each entry is a node with its parent. The root has no parent.
        vector<pair<TreeNode*, TreeNode*>> level;
        level.push_back({root, nullptr});
        while (!level.empty()) {
            TreeNode* targetParent = nullptr;
            bool found = false;
            for (auto& [node, parent] : level) {
                if (node->val == target) {
                    found = true;
                    targetParent = parent;
                    break;
                }
            }
            if (found) {
                vector<int> cousins;
                // The target and its sibling share targetParent. Every other node here is a cousin.
                for (auto& [other, otherParent] : level) {
                    if (otherParent != targetParent) cousins.push_back(other->val);
                }
                sort(cousins.begin(), cousins.end());
                return cousins;
            }
            vector<pair<TreeNode*, TreeNode*>> nextLevel;
            for (auto& [node, parent] : level) {
                if (node->left) nextLevel.push_back({node->left, node});
                if (node->right) nextLevel.push_back({node->right, node});
            }
            level = nextLevel;
        }
        return {};
    }
};
