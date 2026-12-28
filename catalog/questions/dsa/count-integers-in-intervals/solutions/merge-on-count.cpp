#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class CountIntervals {
    vector<pair<int, int>> intervals;

public:
    CountIntervals() {}

    void add(int left, int right) { intervals.push_back({left, right}); }

    int count() {
        if (intervals.empty()) return 0;
        vector<pair<int, int>> ordered = intervals;
        sort(ordered.begin(), ordered.end());
        int covered = 0;  // how many integers the finished runs hold
        // The run being grown.
        int runLeft = ordered[0].first, runRight = ordered[0].second;
        for (auto [left, right] : ordered) {
            if (left > runRight) {
                covered += runRight - runLeft + 1;
                runLeft = left;
                runRight = right;
            } else {
                runRight = max(runRight, right);
            }
        }
        return covered + runRight - runLeft + 1;
    }
};
