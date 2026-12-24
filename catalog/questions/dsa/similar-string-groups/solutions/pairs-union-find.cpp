#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numSimilarGroups(vector<string>& strs) {
        int n = strs.size();
        vector<int> parent(n);
        iota(parent.begin(), parent.end(), 0);
        int groups = n;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                // Stop counting once a third difference shows up: such a pair is never friends.
                int differing = 0;
                for (size_t k = 0; k < strs[i].size() && differing <= 2; k++) {
                    if (strs[i][k] != strs[j][k]) differing++;
                }
                if (differing == 0 || differing == 2) {
                    int rootI = root(parent, i), rootJ = root(parent, j);
                    if (rootI != rootJ) {
                        parent[rootI] = rootJ;
                        groups--;
                    }
                }
            }
        }
        return groups;
    }

private:
    static int root(vector<int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];  // halve the path as we go
            x = parent[x];
        }
        return x;
    }
};
