#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignJobs(vector<vector<int>>& partners, vector<vector<int>>& jobs) {
        const int hours = 24;
        int none = (int)partners.size(); // larger than every partner number, so any partner beats it
        // best[s][e]: the lowest-numbered partner who covers a job from s to e.
        vector<vector<int>> best(hours + 1, vector<int>(hours + 2, none));
        int first = hours; // the hour the earliest partner starts
        for (int i = 0; i < (int)partners.size(); i++) {
            int start = partners[i][0], end = partners[i][1];
            if (i < best[start][end]) best[start][end] = i;
            first = min(first, start);
        }
        for (int s = first; s <= hours; s++) { // nobody covers a job that starts before first
            for (int e = hours; e > s; e--) { // a job ends after it starts
                int above = s > 0 ? best[s - 1][e] : none; // covers the job that starts an hour earlier
                if (above < best[s][e]) best[s][e] = above;
                int right = best[s][e + 1]; // covers the job that ends an hour later
                if (right < best[s][e]) best[s][e] = right;
            }
        }
        vector<int> result;
        for (auto& job : jobs) {
            int found = best[job[0]][job[1]];
            result.push_back(found < none ? found : -1);
        }
        return result;
    }
};
