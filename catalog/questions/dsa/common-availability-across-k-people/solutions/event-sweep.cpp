#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool commonFreeTime(vector<vector<int>>& people) {
        int k = people.size();
        vector<pair<int, int>> events;
        for (auto& flat : people) {
            vector<pair<int, int>> spans;
            for (size_t i = 0; i + 1 < flat.size(); i += 2)
                spans.push_back({flat[i], flat[i + 1]});
            sort(spans.begin(), spans.end());
            vector<pair<int, int>> merged;
            for (auto& sp : spans) {
                if (!merged.empty() && sp.first <= merged.back().second)
                    merged.back().second = max(merged.back().second, sp.second);
                else
                    merged.push_back(sp);
            }
            for (auto& mg : merged) {
                events.push_back({mg.first, 1});
                events.push_back({mg.second + 1, -1});
            }
        }
        sort(events.begin(), events.end());
        int cur = 0;
        for (auto& ev : events) {
            cur += ev.second;
            if (cur == k) return true;
        }
        return false;
    }
};
