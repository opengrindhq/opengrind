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
            best[day] = min({best[day - 1] + costs[0],
                             best[max(0, day - 7)] + costs[1],
                             best[max(0, day - 30)] + costs[2]});
        }
        return best[last];
    }
};
