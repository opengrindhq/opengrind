#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
    // The color takes every free node that touches one of its own.
    void spread(set<int>& mine, const set<int>& theirs, const vector<vector<int>>& touching) {
        set<int> taken;
        for (int here : mine) {
            for (int there : touching[here]) {
                if (!theirs.count(there)) taken.insert(there);
            }
        }
        mine.insert(taken.begin(), taken.end());
    }

public:
    bool btreeGameWinningMove(TreeNode* root, int n, int x) {
        // A node touches its parent and its children.
        vector<vector<int>> touching(n + 1);
        vector<TreeNode*> nodes{root};
        for (size_t i = 0; i < nodes.size(); i++) {  // the list grows as we walk it
            TreeNode* node = nodes[i];
            for (TreeNode* child : {node->left, node->right}) {
                if (child == nullptr) continue;
                nodes.push_back(child);
                touching[node->val].push_back(child->val);
                touching[child->val].push_back(node->val);
            }
        }

        int best = 0;
        for (TreeNode* start : nodes) {
            int y = start->val;
            if (y == x) continue;
            // In each round red takes every free node it touches, then blue does the same.
            set<int> red{x}, blue{y};
            while ((int)(red.size() + blue.size()) < n) {
                spread(red, blue, touching);
                spread(blue, red, touching);
            }
            best = max(best, (int)blue.size());
        }
        return best > n - best;
    }
};
