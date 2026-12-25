#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(TreeNode* root) {
        int total = 0;
        vector<TreeNode*> level{root};
        while (!level.empty()) {
            vector<int> values;
            vector<TreeNode*> next;
            for (TreeNode* node : level) {
                values.push_back(node->val);
                if (node->left) next.push_back(node->left);
                if (node->right) next.push_back(node->right);
            }
            vector<int> target = values;
            sort(target.begin(), target.end());
            for (int i = 0; i < (int)values.size(); i++) {
                if (values[i] != target[i]) {
                    int j = i;
                    while (values[j] != target[i]) j++;
                    swap(values[i], values[j]);
                    total++;
                }
            }
            level = next;
        }
        return total;
    }
};
