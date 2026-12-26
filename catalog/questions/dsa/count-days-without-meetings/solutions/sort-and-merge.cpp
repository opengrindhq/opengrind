#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countDays(int days, vector<vector<int>>& meetings) {
        vector<vector<int>> ordered = meetings;
        sort(ordered.begin(), ordered.end());
        long long covered = 0;
        int blockStart = ordered[0][0], blockEnd = ordered[0][1];
        for (size_t i = 1; i < ordered.size(); i++) {
            int start = ordered[i][0], end = ordered[i][1];
            if (start > blockEnd) {
                covered += blockEnd - blockStart + 1;
                blockStart = start;
                blockEnd = end;
            } else {
                blockEnd = max(blockEnd, end);
            }
        }
        covered += blockEnd - blockStart + 1;
        return days - (int)covered;
    }
};
