#include <vector>
using namespace std;

class Solution {
public:
    int countUniformDiagonals(TreeNode* root) {
        int count = 0;
        vector<TreeNode*> starts;
        if (root) starts.push_back(root);
        while (!starts.empty()) {
            TreeNode* start = starts.back();
            starts.pop_back();
            bool uniform = true;
            int length = 0;
            for (TreeNode* node = start; node; node = node->right) {
                length++;
                if (node->val != start->val) uniform = false;
                if (node->left) starts.push_back(node->left);
            }
            if (uniform && length >= 2) count++;
        }
        return count;
    }
};
