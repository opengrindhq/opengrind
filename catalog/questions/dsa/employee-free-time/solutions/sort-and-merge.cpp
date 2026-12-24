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
        sort(blocks.begin(), blocks.end());
        vector<vector<int>> merged;
        for (auto& [start, end] : blocks) {
            if (!merged.empty() && start <= merged.back()[1])
                // Overlapping or touching: the kept block ends at the later of the two ends.
                merged.back()[1] = max(merged.back()[1], end);
            else
                merged.push_back({start, end});
        }
        // Each gap runs from the end of one kept block to the start of the next.
        vector<vector<int>> gaps;
        for (size_t i = 0; i + 1 < merged.size(); i++)
            gaps.push_back({merged[i][1], merged[i + 1][0]});
        return gaps;
    }
};
