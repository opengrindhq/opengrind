#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostConnectPoints(vector<vector<int>>& points) {
        int n = points.size();
        const long long INF = LLONG_MAX / 4;
        vector<bool> inTree(n, false);
        vector<long long> cheapest(n, INF);  // cheapest link from the group to each point
        vector<int> link(n, 0);              // the group point that cheapest link goes to
        cheapest[0] = 0;
        long long total = 0;
        int u = 0;
        for (int round = 0; round < n; round++) {
            inTree[u] = true;
            total += cheapest[u];
            int next = -1;
            long long best = INF;
            for (int v = 0; v < n; v++) {
                if (!inTree[v]) {
                    long long dx = points[v][0] - points[u][0];
                    long long dy = points[v][1] - points[u][1];
                    long long d = (dx < 0 ? -dx : dx) + (dy < 0 ? -dy : dy);
                    if (d < cheapest[v]) {
                        cheapest[v] = d;
                        link[v] = u;
                    }
                    if (cheapest[v] < best) {
                        best = cheapest[v];
                        next = v;
                    }
                }
            }
            u = next;
        }
        return (int)total;
    }
};
