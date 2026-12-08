#include <vector>

using namespace std;

class Solution {
public:
    int countPairs(TreeNode* root, int distance) {
        int good_pairs = 0;
        dfs(root, distance, good_pairs);
        return good_pairs;
    }

private:
    vector<int> dfs(TreeNode* node, int distance, int& good_pairs) {
        if (!node) {
            return {};
        }
        if (!node->left && !node->right) {
            return {1};
        }

        vector<int> left_dists = dfs(node->left, distance, good_pairs);
        vector<int> right_dists = dfs(node->right, distance, good_pairs);

        for (int l : left_dists) {
            for (int r : right_dists) {
                if (l + r <= distance) {
                    good_pairs++;
                }
            }
        }

        vector<int> next_dists;
        for (int d : left_dists) {
            if (d + 1 < distance) {
                next_dists.push_back(d + 1);
            }
        }
        for (int d : right_dists) {
            if (d + 1 < distance) {
                next_dists.push_back(d + 1);
            }
        }
        return next_dists;
    }
};
