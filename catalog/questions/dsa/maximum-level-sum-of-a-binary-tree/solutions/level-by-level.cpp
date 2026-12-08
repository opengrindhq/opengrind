#include <queue>
using namespace std;

class Solution {
public:
    int maxLevelSum(TreeNode* root) {
        queue<TreeNode*> frontier;
        frontier.push(root);
        long long bestSum = 0;
        int bestLevel = 0;
        int level = 0;
        while (!frontier.empty()) {
            level++;
            long long total = 0;
            int size = frontier.size();
            for (int i = 0; i < size; i++) {
                TreeNode* node = frontier.front();
                frontier.pop();
                total += node->val;
                if (node->left != nullptr) {
                    frontier.push(node->left);
                }
                if (node->right != nullptr) {
                    frontier.push(node->right);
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
