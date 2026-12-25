#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(TreeNode* root) {
        int total = 0;
        vector<TreeNode*> below{root};
        while (!below.empty()) {
            vector<TreeNode*> level = below;
            below.clear();
            vector<int> values;
            for (TreeNode* node : level) {
                values.push_back(node->val);
                if (node->left) below.push_back(node->left);
                if (node->right) below.push_back(node->right);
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
        }
        return total;
    }
};
