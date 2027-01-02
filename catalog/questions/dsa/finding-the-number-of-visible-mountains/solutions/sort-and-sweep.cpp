#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int visibleMountains(vector<vector<int>>& peaks) {
        map<pair<int, int>, int> counts;
        for (auto& p : peaks) {
            counts[{p[0] - p[1], p[0] + p[1]}]++;
        }
        vector<pair<pair<int, int>, int>> bases(counts.begin(), counts.end());
        // Equal left ends put the longer base first, so a shorter one behind it is seen as hidden.
        sort(bases.begin(), bases.end(), [](const auto& a, const auto& b) {
            if (a.first.first != b.first.first) return a.first.first < b.first.first;
            return a.first.second > b.first.second;
        });
        int visible = 0, furthest = 0;
        for (auto& [base, copies] : bases) {
            int right = base.second;
            if (right > furthest && copies == 1) visible++;
            furthest = max(furthest, right);
        }
        return visible;
    }
};
