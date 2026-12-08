#include <algorithm>
#include <queue>
#include <utility>
using namespace std;

class Solution {
public:
    int deepestLeftLeaf(TreeNode* root) {
        int best = -1;
        queue<pair<TreeNode*, bool>> q;
        q.push(make_pair(root, false));
        while (!q.empty()) {
            int size = (int)q.size();
            int levelBest = -1;
            for (int i = 0; i < size; i++) {
                pair<TreeNode*, bool> cur = q.front();
                q.pop();
                TreeNode* node = cur.first;
                bool isLeft = cur.second;
                if (isLeft && !node->left && !node->right) {
                    levelBest = max(levelBest, node->val);
                }
                if (node->left) q.push(make_pair(node->left, true));
                if (node->right) q.push(make_pair(node->right, false));
            }
            if (levelBest != -1) best = levelBest;
        }
        return best;
    }
};
