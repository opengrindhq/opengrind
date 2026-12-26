#include <vector>
using namespace std;

class Solution {
public:
    int busyStudent(vector<int>& startTime, vector<int>& endTime, int queryTime) {
        int count = 0;
        for (int i = 0; i < (int)startTime.size(); i++) {
            int start = startTime[i], end = endTime[i];
            if (start <= queryTime && queryTime <= end) {
                count++;
            }
        }
        return count;
    }
};
