#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countInRange(TreeNode* root, vector<int>& lows, vector<int>& highs) {
        // Read the tree smallest value first: left side, node, right side.
        vector<int> values;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (node != nullptr || !stack.empty()) {
            while (node != nullptr) {
                stack.push_back(node);
                node = node->left;
            }
            TreeNode* current = stack.back();
            stack.pop_back();
            values.push_back(current->val);
            node = current->right;
        }

        vector<int> out;
        for (size_t i = 0; i < lows.size(); i++) {
            int low = lows[i], high = highs[i];
            int below = countBelow(values, low);
            int upto = countAtMost(values, high);
            int count = upto - below;
            out.push_back(count);
        }
        return out;
    }

private:
    // How many values are below start. The same as lower_bound.
    static int countBelow(const vector<int>& values, int start) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int value = values[mid];
            if (value < start) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }

    // How many values are at or below end. The same as upper_bound.
    static int countAtMost(const vector<int>& values, int end) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int value = values[mid];
            if (value <= end) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
};
