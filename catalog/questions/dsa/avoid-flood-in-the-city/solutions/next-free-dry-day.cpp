#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> avoidFlood(vector<int>& rains) {
        int n = rains.size();
        vector<int> dryDays;
        for (int day = 0; day < n; day++) {
            if (rains[day] == 0) dryDays.push_back(day);
        }
        int m = dryDays.size();
        vector<int> nextFree(m + 1);
        for (int k = 0; k <= m; k++) nextFree[k] = k;
        auto find = [&](int k) {
            while (nextFree[k] != k) {
                nextFree[k] = nextFree[nextFree[k]];
                k = nextFree[k];
            }
            return k;
        };
        vector<int> ans(n, -1);
        unordered_map<int, int> lastRain;
        for (int day = 0; day < n; day++) {
            int lake = rains[day];
            if (lake == 0) continue;
            auto it = lastRain.find(lake);
            if (it != lastRain.end()) {
                // The lake is full, so a dry day must fall after its last rain and before this one.
                int last = it->second;
                int first = upper_bound(dryDays.begin(), dryDays.end(), last) - dryDays.begin();
                int k = find(first);
                if (k == m || dryDays[k] > day) return {};
                nextFree[k] = k + 1;
                ans[dryDays[k]] = lake;
            }
            lastRain[lake] = day;
        }
        int spare = 1;
        for (int r : rains) spare = max(spare, r + 1);
        for (int spareDay : dryDays) {
            if (ans[spareDay] == -1) ans[spareDay] = spare;
        }
        return ans;
    }
};
