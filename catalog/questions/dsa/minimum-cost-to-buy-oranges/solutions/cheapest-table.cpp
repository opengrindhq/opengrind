#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minOrangeCost(vector<int>& cost, int w) {
        const long long INF = 1000000000000000000LL;  // no way to buy this weight found
        vector<long long> best(w + 1, INF);
        best[0] = 0;  // best[x] is the lowest price for exactly x kg
        for (int x = 1; x <= w; x++) {
            for (int i = 0; i < (int)cost.size(); i++) {
                int size = i + 1;
                int price = cost[i];
                if (price == -1 || size > x) continue;
                int rest = x - size;  // smaller than x, so best[rest] is final
                long long total = best[rest] + price;
                best[x] = min(best[x], total);
            }
        }
        return best[w] >= INF ? -1 : (int)best[w];
    }
};
