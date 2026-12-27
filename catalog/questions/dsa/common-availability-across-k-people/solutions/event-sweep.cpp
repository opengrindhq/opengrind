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
            for (auto& span : spans) {
                if (!merged.empty() && span.first <= merged.back().second)
                    merged.back().second = max(merged.back().second, span.second);
                else
                    merged.push_back(span);
            }
            for (auto& stretch : merged) {
                events.push_back({stretch.first, 1});
                // The end itself is still free time, so this person is gone one moment later.
                events.push_back({stretch.second + 1, -1});
            }
        }
        vector<pair<int, int>> ordered = events;
        sort(ordered.begin(), ordered.end());
        int free = 0;
        for (auto& ev : ordered) {
            int change = ev.second;
            free += change;
            if (free == k) return true;
        }
        return false;
    }
};
