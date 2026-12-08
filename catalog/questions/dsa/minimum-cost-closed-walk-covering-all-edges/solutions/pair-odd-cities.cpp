#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minClosedWalk(int n, vector<vector<int>>& roads) {
        const long long INF = (long long)1e18;
        vector<vector<long long>> d(n, vector<long long>(n, INF));
        vector<int> deg(n, 0);
        long long total = 0;
        for (int i = 0; i < n; i++) d[i][i] = 0;
        for (auto& r : roads) {
            int a = r[0] - 1, b = r[1] - 1;
            d[a][b] = min(d[a][b], (long long)r[2]);
            d[b][a] = d[a][b];
            deg[a]++;
            deg[b]++;
            total += r[2];
        }
        for (int k = 0; k < n; k++)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    d[i][j] = min(d[i][j], d[i][k] + d[k][j]);
        for (int i = 0; i < n; i++)
            if (d[0][i] >= INF) return -1;
        vector<int> odd;
        for (int i = 0; i < n; i++)
            if (deg[i] % 2 == 1) odd.push_back(i);
        int k = odd.size();
        if (k == 0) return (int)total;
        vector<long long> best(1 << k, INF);
        best[0] = 0;
        for (int mask = 1; mask < (1 << k); mask++) {
            if (__builtin_popcount(mask) % 2) continue;
            int i = __builtin_ctz(mask);
            int rest = mask ^ (1 << i);
            for (int j = i + 1; j < k; j++) {
                if ((rest >> j) & 1)
                    best[mask] = min(best[mask], best[rest ^ (1 << j)] + d[odd[i]][odd[j]]);
            }
        }
        return (int)(total + best[(1 << k) - 1]);
    }
};
