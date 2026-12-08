#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stationAtMinutes(vector<int>& dwell, vector<long long>& queries) {
        int n = dwell.size();
        vector<int> stations;
        vector<long long> starts{0};
        for (int i = 0; i < 2 * n; i++) {
            int idx = i < n ? i : 2 * n - 1 - i;
            stations.push_back(idx + 1);
            starts.push_back(starts.back() + dwell[idx]);
        }
        long long loop = starts.back();
        vector<int> answers;
        for (long long q : queries) {
            int stop = upper_bound(starts.begin(), starts.end(), q % loop) - starts.begin() - 1;
            answers.push_back(stations[stop]);
        }
        return answers;
    }
};
