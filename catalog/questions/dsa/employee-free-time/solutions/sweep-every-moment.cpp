#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<vector<int>> freeTime(vector<vector<int>>& schedule) {
        vector<pair<int, int>> blocks;
        for (auto& flat : schedule)
            for (size_t i = 0; i + 1 < flat.size(); i += 2)
                blocks.push_back({flat[i], flat[i + 1]});
        if (blocks.empty()) return {};
        int lo = blocks[0].first, hi = blocks[0].second;
        for (auto& [start, end] : blocks) {
            lo = min(lo, start);
            hi = max(hi, end);
        }
        // busy[i] marks the unit of time from lo + i to lo + i + 1.
        vector<char> busy(hi - lo, 0);
        for (auto& [start, end] : blocks)
            for (int t = start - lo; t < end - lo; t++) busy[t] = 1;
        vector<vector<int>> gaps;
        int i = 0, n = busy.size();
        while (i < n) {
            if (busy[i]) {
                i++;
                continue;
            }
            int j = i;
            while (j < n && !busy[j]) j++;
            gaps.push_back({lo + i, lo + j});
            i = j;
        }
        return gaps;
    }
};
