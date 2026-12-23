#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int widthOfBinaryTree(TreeNode* root) {
        int best = 0;
        vector<TreeNode*> row = {root};
        while (true) {
            vector<int> filled;
            for (int i = 0; i < (int)row.size(); i++) {
                if (row[i] != nullptr) filled.push_back(i);
            }
            if (filled.empty()) return best;
            int first = filled.front();
            int last = filled.back();
            int width = last - first + 1;
            best = max(best, width);
            vector<TreeNode*> nextRow;
            for (TreeNode* node : row) {
                nextRow.push_back(node != nullptr ? node->left : nullptr);
                nextRow.push_back(node != nullptr ? node->right : nullptr);
            }
            row.swap(nextRow);
        }
    }
};
