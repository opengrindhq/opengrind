#include <vector>
using namespace std;

class Solution {
public:
    int buttonWithLongestTime(vector<vector<int>>& events) {
        int bestIndex = -1, bestTime = -1, previous = 0;
        for (const vector<int>& event : events) {
            int index = event[0], time = event[1];
            int pushed = time - previous;
            previous = time;
            if (pushed > bestTime || (pushed == bestTime && index < bestIndex)) {
                bestIndex = index;
                bestTime = pushed;
            }
        }
        return bestIndex;
    }
};
