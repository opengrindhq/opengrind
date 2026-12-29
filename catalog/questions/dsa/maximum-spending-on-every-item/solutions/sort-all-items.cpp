#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSpending(vector<vector<int>>& values) {
        vector<int> ordered;
        for (auto& row : values)
            ordered.insert(ordered.end(), row.begin(), row.end());
        sort(ordered.begin(), ordered.end());
        long long total = 0;
        long long day = 0;
        for (int value : ordered) {
            day++;  // smallest value on day 1
            long long paid = value * day;
            total += paid;
        }
        return total;
    }
};
