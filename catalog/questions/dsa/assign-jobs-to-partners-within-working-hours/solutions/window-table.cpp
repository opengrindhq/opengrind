#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignJobs(vector<vector<int>>& partners, vector<vector<int>>& jobs) {
        const int hours = 24;
        int none = (int)partners.size();
        // best[s][e]: lowest index of a partner who starts at or before s and ends at or after e.
        vector<vector<int>> best(hours + 1, vector<int>(hours + 2, none));
        for (int i = 0; i < (int)partners.size(); i++) {
            int start = partners[i][0], end = partners[i][1];
            best[start][end] = min(best[start][end], i);
        }
        for (int s = 0; s <= hours; s++) {
            for (int e = hours; e >= 0; e--) {
                if (s > 0) best[s][e] = min(best[s][e], best[s - 1][e]);
                best[s][e] = min(best[s][e], best[s][e + 1]);
            }
        }
        vector<int> result;
        for (auto &job : jobs) {
            int found = best[job[0]][job[1]];
            result.push_back(found < none ? found : -1);
        }
        return result;
    }
};
