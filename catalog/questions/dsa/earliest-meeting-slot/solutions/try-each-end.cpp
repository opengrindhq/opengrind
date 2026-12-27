#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestSlot(vector<vector<int>>& intervals, int duration) {
        vector<int> candidates = {0}; // the earliest fit starts at 0 or where a meeting ends
        for (const auto& meeting : intervals) candidates.push_back(meeting[1]);
        sort(candidates.begin(), candidates.end());
        for (int candidate : candidates) {
            int finish = candidate + duration;
            if (finish > 1440) break; // later starts run past midnight too
            bool fits = true;
            for (const auto& meeting : intervals) {
                int start = meeting[0], end = meeting[1];
                if (start < finish && candidate < end) { // the two share some time
                    fits = false;
                    break;
                }
            }
            if (fits) return candidate;
        }
        return -1;
    }
};
