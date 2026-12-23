#include <vector>
using namespace std;

class Solution {
public:
    int findCheapestPrice(int n, vector<vector<int>>& flights, int src, int dst, int k) {
        const long long INF = 1000000000000000000LL;
        vector<long long> cost(n, INF);
        cost[src] = 0;
        // After round j, cost[c] is the cheapest trip to c using at most j flights.
        for (int round = 0; round <= k; round++) {
            vector<long long> before = cost;
            for (const vector<int>& f : flights) {
                int a = f[0], b = f[1], price = f[2];
                long long total = before[a] + price;
                if (total < cost[b]) {
                    cost[b] = total;
                }
            }
        }
        return cost[dst] == INF ? -1 : (int)cost[dst];
    }
};
