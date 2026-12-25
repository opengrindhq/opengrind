#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> averageOfLevels(TreeNode* root) {
        vector<double> averages;
        queue<TreeNode*> q;
        q.push(root);
        while (!q.empty()) {
            // The queue holds one whole level and nothing else, so its length now is the level's size.
            int size = q.size();
            double total = 0;
            for (int taken = 1; taken <= size; taken++) {
                TreeNode* node = q.front();
                q.pop();
                total += node->val;
                if (node->left != nullptr) q.push(node->left);
                if (node->right != nullptr) q.push(node->right);
            }
            double average = total / size;
            averages.push_back(average);
        }
        return averages;
    }
};
