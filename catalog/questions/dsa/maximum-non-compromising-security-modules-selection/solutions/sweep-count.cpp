#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSelectedModules(vector<int>& capacities, vector<int>& thresholds) {
        vector<pair<int, int>> events;
        for (int e : thresholds) events.push_back({e, 1});
        for (int s : capacities) events.push_back({s, -1});
        sort(events.begin(), events.end());
        int open = 0, best = 0;
        for (const auto& ev : events) {
            open += ev.second;
            best = max(best, open);
        }
        return best;
    }
};
