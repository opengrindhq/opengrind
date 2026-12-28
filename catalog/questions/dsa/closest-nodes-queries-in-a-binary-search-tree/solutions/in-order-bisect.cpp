#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> closestNodes(TreeNode* root, vector<int>& queries) {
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

        vector<vector<int>> answer;
        for (int q : queries) {
            int count = countAtMost(values, q);
            int lower = count > 0 ? values[count - 1] : -1;
            int first = firstAtLeast(values, q);
            int upper = first < (int)values.size() ? values[first] : -1;
            answer.push_back({lower, upper});
        }
        return answer;
    }

private:
    // How many values are at most q.
    static int countAtMost(const vector<int>& values, int q) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int value = values[mid];
            if (value <= q) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }

    // Position of the first value that is at least q.
    static int firstAtLeast(const vector<int>& values, int q) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int value = values[mid];
            if (value < q) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
};
