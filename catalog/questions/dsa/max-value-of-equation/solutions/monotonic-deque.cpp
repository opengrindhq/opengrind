#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxValueOfEquation(vector<vector<int>>& points, int k) {
        long long best = 0;
        bool found = false;
        deque<int> window;  // indices of earlier points, scores (y - x) decreasing from front to back
        for (int j = 0; j < (int)points.size(); j++) {
            long long xj = points[j][0], yj = points[j][1];
            while (!window.empty() && xj - points[window.front()][0] > k) window.pop_front();
            if (!window.empty()) {
                int i = window.front();
                long long value = (points[i][1] - points[i][0]) + yj + xj;
                if (!found || value > best) best = value;
                found = true;
            }
            long long score = yj - xj;
            while (!window.empty() && points[window.back()][1] - points[window.back()][0] <= score) window.pop_back();
            window.push_back(j);
        }
        return (int)best;
    }
};
