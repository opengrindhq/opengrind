#include <algorithm>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int maxResources(vector<int>& starts, vector<int>& ends, vector<int>& counts) {
        vector<tuple<int, int, int>> events;
        for (size_t i = 0; i < starts.size(); i++) {
            events.emplace_back(starts[i], 1, counts[i]);
            events.emplace_back(ends[i], 0, -counts[i]);
        }
        sort(events.begin(), events.end());
        int current = 0, best = 0;
        for (auto& e : events) {
            current += get<2>(e);
            best = max(best, current);
        }
        return best;
    }
};
