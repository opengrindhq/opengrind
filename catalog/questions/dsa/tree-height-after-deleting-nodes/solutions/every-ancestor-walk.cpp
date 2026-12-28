#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int heightAfterDeletions(vector<int>& parent, vector<int>& deleted) {
        int n = parent.size();
        vector<bool> gone(n, false);
        for (int d : deleted) gone[d] = true;
        int best = 0;
        for (int v = 0; v < n; v++) {
            if (gone[v]) continue;
            int count = 0, u = v;
            while (u != -1) {
                if (!gone[u]) count++;
                u = parent[u];
            }
            best = max(best, count);
        }
        return best;
    }
};
