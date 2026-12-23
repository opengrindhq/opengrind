#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> avoidFlood(vector<int>& rains) {
        int n = rains.size();
        vector<int> ans(n, -1);
        vector<bool> used(n, false);
        unordered_map<int, int> lastRain;
        for (int day = 0; day < n; day++) {
            int lake = rains[day];
            if (lake == 0) continue;
            auto it = lastRain.find(lake);
            if (it != lastRain.end()) {
                // The lake is full. Walk forward from its last rain and take the first dry day nobody has claimed yet.
                int last = it->second;
                int d = last + 1;
                while (d < day && (rains[d] != 0 || used[d])) d++;
                if (d == day) return {};
                used[d] = true;
                ans[d] = lake;
            }
            lastRain[lake] = day;
        }
        // A dry day nobody claimed gets a lake that never rains: any number above the largest one.
        int spare = *max_element(rains.begin(), rains.end()) + 1;
        for (int spareDay = 0; spareDay < n; spareDay++) {
            if (rains[spareDay] == 0 && ans[spareDay] == -1) ans[spareDay] = spare;
        }
        return ans;
    }
};
