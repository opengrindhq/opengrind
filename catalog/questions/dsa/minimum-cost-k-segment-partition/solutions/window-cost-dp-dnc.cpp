#include <algorithm>
#include <climits>
#include <functional>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSplitCost(vector<int>& taskIds, int k) {
        int n = taskIds.size();
        vector<int> prev(n, -1);
        unordered_map<int, int> lastSeen;
        for (int r = 0; r < n; r++) {
            auto it = lastSeen.find(taskIds[r]);
            if (it != lastSeen.end()) prev[r] = it->second;
            lastSeen[taskIds[r]] = r;
        }
        vector<vector<long long>> cost(n, vector<long long>(n, 0));
        for (int l = 0; l < n; l++) {
            long long running = 0;
            for (int r = l; r < n; r++) {
                if (prev[r] >= l) running += r - prev[r];
                cost[l][r] = running;
            }
        }
        const long long INF = LLONG_MAX / 4;
        vector<long long> layer(n + 1, INF);
        for (int m = 1; m <= n; m++) layer[m] = cost[0][m - 1];
        for (int j = 2; j <= k; j++) {
            vector<long long> nxt(n + 1, INF);
            function<void(int, int, int, int)> fill = [&](int lo, int hi, int optLo, int optHi) {
                if (lo > hi) return;
                int mid = (lo + hi) / 2;
                long long bestVal = INF;
                int bestS = optLo;
                for (int s = optLo; s <= min(optHi, mid - 1); s++) {
                    long long v = layer[s] + cost[s][mid - 1];
                    if (v < bestVal) { bestVal = v; bestS = s; }
                }
                nxt[mid] = bestVal;
                fill(lo, mid - 1, optLo, bestS);
                fill(mid + 1, hi, bestS, optHi);
            };
            fill(j, n, j - 1, n - 1);
            layer = nxt;
        }
        return (int)layer[n];
    }
};
