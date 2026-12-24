#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int mincostTickets(vector<int>& days, vector<int>& costs) {
        int last = days.back();
        vector<bool> travel(last + 1, false);
        for (int day : days) travel[day] = true;
        vector<int> best(last + 1, 0);
        for (int day = 1; day <= last; day++) {
            if (!travel[day]) {
                best[day] = best[day - 1];
                continue;
            }
            // A pass that ends today leaves only the days before it to pay for. Before day 1 there is nothing to pay.
            int beforeDay = day - 1;
            int beforeWeek = max(0, day - 7);
            int beforeMonth = max(0, day - 30);
            int withDay = best[beforeDay] + costs[0];
            int withWeek = best[beforeWeek] + costs[1];
            int withMonth = best[beforeMonth] + costs[2];
            int cheapest = min({withDay, withWeek, withMonth});
            best[day] = cheapest;
        }
        return best[last];
    }
};
