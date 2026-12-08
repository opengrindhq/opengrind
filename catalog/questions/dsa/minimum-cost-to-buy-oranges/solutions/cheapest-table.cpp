#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minOrangeCost(vector<int>& cost, int w) {
        const long long INF = 1000000000000000000LL;
        vector<long long> best(w + 1, INF);
        best[0] = 0;
        for (int x = 1; x <= w; x++) {
            for (int i = 0; i < (int)cost.size(); i++) {
                int size = i + 1;
                if (cost[i] == -1 || size > x) continue;
                best[x] = min(best[x], best[x - size] + cost[i]);
            }
        }
        return best[w] >= INF ? -1 : (int)best[w];
    }
};
