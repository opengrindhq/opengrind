#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRooms(vector<vector<int>>& intervals) {
        int n = intervals.size();
        vector<int> starts, ends;
        for (auto& iv : intervals) {
            starts.push_back(iv[0]);
            ends.push_back(iv[1]);
        }
        sort(starts.begin(), starts.end());
        sort(ends.begin(), ends.end());
        int busy = 0, best = 0, i = 0, j = 0;
        while (i < n) {
            int start = starts[i], end = ends[j];
            if (start < end) { // at a tie the end goes first
                busy++;
                best = max(best, busy);
                i++;
            } else {
                busy--;
                j++;
            }
        }
        return best;
    }
};
