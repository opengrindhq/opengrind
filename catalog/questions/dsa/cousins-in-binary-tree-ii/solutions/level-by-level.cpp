#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* replaceValueInTree(TreeNode* root) {
        root->val = 0;
        vector<TreeNode*> level{root};
        while (!level.empty()) {
            // Read every sibling group and the total of the next level before any value is written.
            vector<vector<TreeNode*>> groups;
            vector<long long> groupSums;
            vector<TreeNode*> nextLevel;
            long long nextTotal = 0;
            for (TreeNode* node : level) {
                vector<TreeNode*> children;
                if (node->left) {
                    children.push_back(node->left);
                }
                if (node->right) {
                    children.push_back(node->right);
                }
                long long childrenSum = 0;
                for (TreeNode* child : children) {
                    childrenSum += child->val;
                }
                groups.push_back(children);
                groupSums.push_back(childrenSum);
                nextTotal += childrenSum;
                nextLevel.insert(nextLevel.end(), children.begin(), children.end());
            }
            for (size_t g = 0; g < groups.size(); g++) {
                long long cousinsSum = nextTotal - groupSums[g];
                for (TreeNode* child : groups[g]) {
                    child->val = (int)cousinsSum;
                }
            }
            level.swap(nextLevel);
        }
        return root;
    }
};
