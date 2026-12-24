#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int scheduleCourse(vector<vector<int>>& courses) {
        sort(courses.begin(), courses.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[1] < b[1]; });
        priority_queue<int> taken;  // a max-heap of durations
        int total = 0;  // days used by the courses taken
        for (const auto& course : courses) {
            int duration = course[0], lastDay = course[1];
            taken.push(duration);
            int needed = total + duration;
            total = needed;
            if (needed > lastDay) {
                int longest = taken.top();  // may be the course just added
                taken.pop();
                total = needed - longest;
            }
        }
        return (int)taken.size();
    }
};
