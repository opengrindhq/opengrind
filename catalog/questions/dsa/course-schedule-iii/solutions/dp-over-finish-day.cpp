#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int scheduleCourse(vector<vector<int>>& courses) {
        sort(courses.begin(), courses.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[1] < b[1]; });
        int limit = courses.back()[1];  // the latest last day
        // best[t]: the most courses that take exactly t days in total with every last day met, or -1 if none.
        vector<int> best(limit + 1, -1);
        best[0] = 0;
        for (const auto& course : courses) {
            int duration = course[0], lastDay = course[1];
            for (int t = lastDay; t >= duration; t--) {  // downward, so a course is never counted twice
                int before = t - duration;
                if (best[before] >= 0) best[t] = max(best[t], best[before] + 1);
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
