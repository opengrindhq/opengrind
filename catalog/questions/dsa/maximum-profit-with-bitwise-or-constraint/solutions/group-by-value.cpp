#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    long long maxProfit(vector<int>& a, vector<int>& b, int k) {
        vector<long long> total(1024, 0);
        for (size_t i = 0; i < a.size(); i++) total[a[i]] += b[i];
        vector<long long> best(1024, -1);
        best[0] = 0;
        for (int v = 0; v < 1024; v++) {
            if (v > k || total[v] == 0) continue;
            vector<long long> next = best;
            for (int o = 0; o <= k; o++) {
                if (best[o] < 0) continue;
                int t = o | v;
                if (t <= k) next[t] = max(next[t], best[o] + total[v]);
            }
            best = next;
        }
        long long ans = 0;
        for (int o = 0; o <= k; o++) ans = max(ans, best[o]);
        return ans;
    }
};
