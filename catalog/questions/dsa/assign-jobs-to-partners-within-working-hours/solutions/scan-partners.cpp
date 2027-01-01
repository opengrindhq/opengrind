#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignJobs(vector<vector<int>>& partners, vector<vector<int>>& jobs) {
        vector<int> result;
        for (auto& job : jobs) {
            int s = job[0], e = job[1];
            int answer = -1;
            for (int i = 0; i < (int)partners.size(); i++) {
                int start = partners[i][0], end = partners[i][1];
                if (start <= s && e <= end) {
                    answer = i;
                    break;
                }
            }
            result.push_back(answer);
        }
        return result;
    }
};
