#include <vector>
using namespace std;

class Solution {
public:
    long long earliestArrival(int n, vector<vector<int>>& edges, vector<int>& periods, int src, int des) {
        const long long inf = 1LL << 62;
        vector<long long> best(n, inf);
        best[src] = 0;
        bool changed = true;
        while (changed) {
            changed = false;
            for (auto& e : edges) {
                int u = e[0], v = e[1], w = e[2];
                for (int side = 0; side < 2; side++) {
                    int a = side == 0 ? u : v;
                    int b = side == 0 ? v : u;
                    if (best[a] == inf) continue;
                    long long p = periods[a];
                    long long leave = (best[a] + p - 1) / p * p;
                    long long arrive = leave + w;
                    if (arrive < best[b]) {
                        best[b] = arrive;
                        changed = true;
                    }
                }
            }
        }
        return best[des] < inf ? best[des] : -1;
    }
};
