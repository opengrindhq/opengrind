#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int deepestLeftLeaf(TreeNode* root) {
        int best = -1;
        vector<pair<TreeNode*, bool>> level = {{root, false}};
        while (!level.empty()) {
            int levelBest = -1;
            vector<pair<TreeNode*, bool>> nextLevel;
            for (auto [node, isLeft] : level) {
                if (isLeft && !node->left && !node->right) {
                    levelBest = max(levelBest, node->val);
                }
                if (node->left) nextLevel.push_back({node->left, true});
                if (node->right) nextLevel.push_back({node->right, false});
            }
            if (levelBest != -1) best = levelBest;
            level = nextLevel;
        }
        return best;
    }
};
