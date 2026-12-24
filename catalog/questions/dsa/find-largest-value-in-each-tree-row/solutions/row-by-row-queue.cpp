#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestValues(TreeNode* root) {
        vector<int> result;
        vector<TreeNode*> row;
        if (root != nullptr) row.push_back(root);
        while (!row.empty()) {
            // Start from a value in this row, not from 0: every value may be negative.
            int best = row[0]->val;
            vector<TreeNode*> nextRow;
            for (TreeNode* node : row) {
                best = max(best, node->val);
                if (node->left != nullptr) nextRow.push_back(node->left);
                if (node->right != nullptr) nextRow.push_back(node->right);
            }
            result.push_back(best);
            row = nextRow;
        }
        return result;
    }
};
