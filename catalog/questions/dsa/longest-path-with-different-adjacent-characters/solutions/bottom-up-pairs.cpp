#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPath(vector<int>& parent, string s) {
        int n = parent.size();
        vector<vector<int>> children(n);
        for (int v = 1; v < n; v++) children[parent[v]].push_back(v);

        // Breadth-first order from the root, so every node comes before its children.
        vector<int> order = {0};
        for (size_t i = 0; i < order.size(); i++) {
            for (int c : children[order[i]]) order.push_back(c);
        }

        vector<int> down(n, 1);  // the longest valid chain that starts at v and goes down
        int best = 1;
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            int first = 0, second = 0;  // the two longest valid chains hanging below v
            for (int c : children[v]) {
                if (s[c] != s[v]) {
                    if (down[c] > first) {
                        second = first;
                        first = down[c];
                    } else if (down[c] > second) {
                        second = down[c];
                    }
                }
            }
            int chain = first + 1;             // one side can carry on up to the parent
            int through = first + second + 1;  // both sides, with v as the highest node
            down[v] = chain;
            best = max(best, through);
        }
        return best;
    }
};
