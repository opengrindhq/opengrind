#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stationAtMinutes(vector<int>& dwell, vector<long long>& queries) {
        int n = dwell.size();
        vector<int> stations;         // the stops of one loop: out, then back
        vector<long long> starts{0};  // starts[i] is the minute stop i begins
        for (int i = 0; i < 2 * n; i++) {
            int station = i < n ? i + 1 : 2 * n - i;
            long long start = starts.back();
            int wait = dwell[station - 1];
            stations.push_back(station);
            starts.push_back(start + wait);  // the next stop begins when this one ends
        }
        long long loop = starts.back();

        vector<int> answers;
        for (long long q : queries) {
            long long t = q % loop;  // the minute within its loop
            // Stop lo begins at or before minute t. Every stop after hi begins later than t.
            int lo = 0, hi = 2 * n;
            while (lo < hi) {
                int mid = (lo + hi + 1) / 2;
                if (starts[mid] <= t) lo = mid;
                else hi = mid - 1;
            }
            answers.push_back(stations[lo]);
        }
        return answers;
    }
};
