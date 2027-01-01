#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int buttonWithLongestTime(vector<vector<int>>& events) {
        vector<int> times = {events[0][1]};  // the first press counts from time 0
        for (size_t i = 1; i < events.size(); i++) {
            int previous = events[i - 1][1];
            int time = events[i][1];
            times.push_back(time - previous);
        }
        int longest = *max_element(times.begin(), times.end());
        int bestIndex = INT_MAX;
        for (size_t i = 0; i < events.size(); i++) {
            if (times[i] == longest) bestIndex = min(bestIndex, events[i][0]);
        }
        return bestIndex;
    }
};
