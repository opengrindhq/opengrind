#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findRightInterval(vector<vector<int>>& intervals) {
        int n = intervals.size();
        vector<int> answer(n);
        for (int i = 0; i < n; i++) {
            int end = intervals[i][1];
            int best = -1; // the far-enough interval with the smallest start so far
            for (int j = 0; j < n; j++) {
                int start = intervals[j][0];
                if (start >= end && (best == -1 || start < intervals[best][0])) {
                    best = j;
                }
            }
            answer[i] = best;
        }
        return answer;
    }
};
