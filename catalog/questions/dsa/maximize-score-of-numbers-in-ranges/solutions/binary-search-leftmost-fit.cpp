#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxPossibleScore(vector<int>& start, int d) {
        vector<long long> points(start.begin(), start.end());
        sort(points.begin(), points.end());
        int n = points.size();
        long long low = 0, high = (points[n - 1] + d - points[0]) / (n - 1);
        while (low < high) {
            long long gap = (low + high + 1) / 2;
            // Place each number as far left as the gap allows, and check it still lies in its range.
            long long previous = points[0];
            bool fits = true;
            for (int i = 1; i < n && fits; i++) {
                long long spot = max(points[i], previous + gap);
                if (spot > points[i] + d) fits = false;
                previous = spot;
            }
            if (fits) low = gap;
            else high = gap - 1;
        }
        return (int)low;
    }
};
