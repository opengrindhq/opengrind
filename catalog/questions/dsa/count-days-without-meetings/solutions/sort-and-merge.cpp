#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countDays(int days, vector<vector<int>>& meetings) {
        sort(meetings.begin(), meetings.end());
        long long covered = 0;
        int blockStart = meetings[0][0], blockEnd = meetings[0][1];
        for (size_t i = 1; i < meetings.size(); i++) {
            if (meetings[i][0] > blockEnd) {
                covered += blockEnd - blockStart + 1;
                blockStart = meetings[i][0];
                blockEnd = meetings[i][1];
            } else {
                blockEnd = max(blockEnd, meetings[i][1]);
            }
        }
        covered += blockEnd - blockStart + 1;
        return days - (int)covered;
    }
};
