#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxOverlappingInWindow(vector<vector<int>>& intervals, int k) {
        vector<pair<int, int>> marks;
        for (auto& iv : intervals) {
            marks.push_back({iv[0] - k, 1});
            marks.push_back({iv[1] + 1, -1});
        }
        sort(marks.begin(), marks.end());
        int best = 0, current = 0;
        for (auto& mark : marks) {
            current += mark.second;
            best = max(best, current);
        }
        return best;
    }
};
