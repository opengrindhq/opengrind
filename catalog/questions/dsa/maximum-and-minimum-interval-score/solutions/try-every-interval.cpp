#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxMinIntervalScore(vector<int>& values) {
        int n = values.size();
        // The score only changes when an end passes a value, so the values are enough to try as ends.
        set<int> distinct(values.begin(), values.end());
        vector<int> ends(distinct.begin(), distinct.end());
        // One more end past the largest value, so an interval can also hold nothing.
        ends.push_back(ends.back() + 1);
        int best = -n, worst = n;
        for (size_t i = 0; i < ends.size(); i++) {
            for (size_t j = i; j < ends.size(); j++) {
                int x = ends[i], y = ends[j];
                int inside = 0;
                for (int value : values) {
                    if (x <= value && value <= y) inside++;
                }
                int outside = n - inside;
                int score = inside - outside;
                best = max(best, score);
                worst = min(worst, score);
            }
        }
        return {best, worst};
    }
};
