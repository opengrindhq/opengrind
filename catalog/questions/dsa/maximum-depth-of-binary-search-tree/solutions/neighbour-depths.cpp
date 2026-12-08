#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDepth(vector<int>& arr) {
        int n = arr.size();
        vector<int> prv(n + 2), nxt(n + 2), before(n + 2), after(n + 2), depth(n + 2, 0);
        for (int v = 0; v <= n + 1; v++) {
            prv[v] = v - 1;
            nxt[v] = v + 1;
        }
        for (int i = n - 1; i >= 0; i--) {
            int x = arr[i];
            before[x] = prv[x];
            after[x] = nxt[x];
            nxt[prv[x]] = nxt[x];
            prv[nxt[x]] = prv[x];
        }
        int best = 0;
        for (int i = 0; i < n; i++) {
            int x = arr[i];
            depth[x] = 1 + max(depth[before[x]], depth[after[x]]);
            best = max(best, depth[x]);
        }
        return best;
    }
};
