#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxWeight(vector<int>& pizzas) {
        vector<int> ranked = pizzas;
        sort(ranked.begin(), ranked.end(), greater<int>());
        int days = ranked.size() / 4;
        int oddDays = (days + 1) / 2;
        int evenDays = days / 2;
        // best[odd][even]: the largest gain from that many odd and even days, in any order.
        vector<vector<long long>> best(oddDays + 1, vector<long long>(evenDays + 1, 0));
        for (int odd = 0; odd <= oddDays; odd++) {
            for (int even = 0; even <= evenDays; even++) {
                int used = odd + 2 * even;  // an odd day uses one heavy pizza, an even day two
                if (used == 0) {
                    continue;
                }
                int gain = ranked[used - 1];  // the last day gains the last heavy pizza used
                long long before;
                if (odd == 0) {
                    before = best[odd][even - 1];
                } else if (even == 0) {
                    before = best[odd - 1][even];
                } else {
                    long long oddLast = best[odd - 1][even];
                    long long evenLast = best[odd][even - 1];
                    before = max(oddLast, evenLast);
                }
                long long total = before + gain;
                best[odd][even] = total;
            }
        }
        return best[oddDays][evenDays];
    }
};
