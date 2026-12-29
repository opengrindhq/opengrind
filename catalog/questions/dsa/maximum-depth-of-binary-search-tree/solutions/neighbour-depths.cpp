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
            int last = arr[i];
            int lo = prv[last], hi = nxt[last];
            before[last] = lo;
            after[last] = hi;
            nxt[lo] = hi;
            prv[hi] = lo;
        }
        int best = 0;
        for (int i = 0; i < n; i++) {
            int x = arr[i];
            int small = before[x], large = after[x];
            depth[x] = 1 + max(depth[small], depth[large]);
            best = max(best, depth[x]);
        }
        return best;
    }
};
