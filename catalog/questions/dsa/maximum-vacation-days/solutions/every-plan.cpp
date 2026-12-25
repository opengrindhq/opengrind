#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // The most vacation days from this week to the end, standing in `city` on its Monday.
    int bestFrom(vector<vector<int>>& flights, vector<vector<int>>& days, int city, int week) {
        int n = days.size(), k = days[0].size();
        if (week == k) return 0;
        vector<int> totals;
        for (int there = 0; there < n; there++) {
            if (there == city || flights[city][there] == 1) {
                int gain = days[there][week];
                int rest = bestFrom(flights, days, there, week + 1);
                totals.push_back(gain + rest);
            }
        }
        int best = *max_element(totals.begin(), totals.end());
        return best;
    }

public:
    int maxVacationDays(vector<vector<int>>& flights, vector<vector<int>>& days) {
        return bestFrom(flights, days, 0, 0);
    }
};
