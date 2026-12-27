#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findConflictingMeetings(vector<vector<int>>& meetings) {
        int n = meetings.size();
        vector<int> ans;
        for (int i = 0; i < n; i++) {
            int s = meetings[i][0], e = meetings[i][1];
            int found = -1;
            for (int j = 0; j < n; j++) {
                if (j != i && meetings[j][0] < e && s < meetings[j][1]) {
                    found = j;
                    break;
                }
            }
            ans.push_back(found);
        }
        return ans;
    }
};
