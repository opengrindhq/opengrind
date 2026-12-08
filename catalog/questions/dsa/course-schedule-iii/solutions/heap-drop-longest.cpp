#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int scheduleCourse(vector<vector<int>>& courses) {
        sort(courses.begin(), courses.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[1] < b[1]; });
        priority_queue<int> taken;
        long long total = 0;
        for (const auto& c : courses) {
            taken.push(c[0]);
            total += c[0];
            if (total > c[1]) {
                total -= taken.top();
                taken.pop();
            }
        }
        return (int)taken.size();
    }
};
