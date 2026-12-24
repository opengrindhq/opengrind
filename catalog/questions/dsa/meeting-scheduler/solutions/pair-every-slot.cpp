#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> meetingScheduler(vector<vector<int>>& slots1, vector<vector<int>>& slots2, int duration) {
        vector<int> best;
        for (const vector<int>& first : slots1) {
            for (const vector<int>& second : slots2) {
                int start = max(first[0], second[0]);  // the later start
                int end = min(first[1], second[1]);    // the earlier end
                int length = end - start;
                if (length >= duration && (best.empty() || start < best[0])) {
                    best = {start, start + duration};
                }
            }
        }
        return best;
    }
};
