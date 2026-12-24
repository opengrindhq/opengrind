#include <queue>
using namespace std;

class Solution {
public:
    int maxLevelSum(TreeNode* root) {
        queue<TreeNode*> queue;
        queue.push(root);
        long long bestSum = 0;
        int bestLevel = 0;
        int level = 0;
        while (!queue.empty()) {
            level++;
            long long total = 0;
            // The queue holds this level and nothing else, so its size now is how many nodes to add.
            int size = queue.size();
            for (int i = 0; i < size; i++) {
                TreeNode* node = queue.front();
                queue.pop();
                total += node->val;
                if (node->left != nullptr) {
                    queue.push(node->left);
                }
                if (node->right != nullptr) {
                    queue.push(node->right);
                }
            }
            if (bestLevel == 0 || total > bestSum) {
                bestSum = total;
                bestLevel = level;
            }
        }
        return bestLevel;
    }
};
