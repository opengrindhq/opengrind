#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTwoEvents(vector<vector<int>>& events) {
        int n = events.size();
        int best = 0;
        for (auto& e : events) best = max(best, e[2]);
        for (int i = 0; i < n; i++) {
            int end = events[i][1], value = events[i][2];
            for (int j = 0; j < n; j++) {
                if (i != j && end < events[j][0]) {
                    best = max(best, value + events[j][2]);
                }
            }
        }
        return best;
    }
};
