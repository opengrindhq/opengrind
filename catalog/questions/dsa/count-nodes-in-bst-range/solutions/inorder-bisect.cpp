#include <algorithm>
#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countInRange(TreeNode* root, vector<int>& lows, vector<int>& highs) {
        vector<int> values;
        stack<TreeNode*> st;
        TreeNode* node = root;
        while (node != nullptr || !st.empty()) {
            while (node != nullptr) {
                st.push(node);
                node = node->left;
            }
            node = st.top();
            st.pop();
            values.push_back(node->val);
            node = node->right;
        }
        vector<int> out;
        for (size_t i = 0; i < lows.size(); i++) {
            int below = lower_bound(values.begin(), values.end(), lows[i]) - values.begin();
            int upto = upper_bound(values.begin(), values.end(), highs[i]) - values.begin();
            out.push_back(upto - below);
        }
        return out;
    }
};
