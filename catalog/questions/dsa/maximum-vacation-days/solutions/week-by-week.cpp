#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxVacationDays(vector<vector<int>>& flights, vector<vector<int>>& days) {
        int n = days.size(), k = days[0].size();
        const int unreachable = -1;
        vector<int> total(n, unreachable);
        total[0] = 0;
        for (int week = 0; week < k; week++) {
            vector<int> now(n, unreachable);
            for (int here = 0; here < n; here++) {
                if (total[here] == unreachable) continue;
                for (int there = 0; there < n; there++) {
                    if (there == here || flights[here][there] == 1) {
                        now[there] = max(now[there], total[here] + days[there][week]);
                    }
                }
            }
            total = now;
        }
        return *max_element(total.begin(), total.end());
    }
};
