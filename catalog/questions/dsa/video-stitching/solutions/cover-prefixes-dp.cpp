#include <vector>
using namespace std;

class Solution {
public:
    int videoStitching(vector<vector<int>>& clips, int time) {
        // best[t] is the fewest clips that cover the stretch from 0 to t.
        // One more than all the clips marks "can't be covered", and never wins.
        int unreachable = (int)clips.size() + 1;
        vector<int> best(time + 1, unreachable);
        best[0] = 0;
        for (int t = 1; t <= time; t++) {
            int fewest = unreachable;
            int cameFrom = 0; // where the last clip starts, in the cheapest cover found
            for (auto& clip : clips) {
                int start = clip[0], end = clip[1];
                // The last clip must show the second just before t, and the clips before it cover 0 to its start.
                if (start < t && t <= end && best[start] + 1 < fewest) {
                    fewest = best[start] + 1;
                    cameFrom = start;
                }
            }
            best[t] = fewest;
        }
        return best[time] < unreachable ? best[time] : -1;
    }
};
