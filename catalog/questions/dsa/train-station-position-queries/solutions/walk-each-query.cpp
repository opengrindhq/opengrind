#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stationAtMinutes(vector<int>& dwell, vector<long long>& queries) {
        int n = dwell.size();
        vector<int> stations, waits;  // the stops of one loop: out, then back
        long long loop = 0;
        for (int i = 0; i < 2 * n; i++) {
            int station = i < n ? i + 1 : 2 * n - i;
            stations.push_back(station);
            waits.push_back(dwell[station - 1]);
            loop += waits[i];
        }
        vector<int> answers;
        for (long long q : queries) {
            long long t = q % loop;  // the minute within its loop
            long long left = t;
            int k = 0;
            while (left >= waits[k]) {  // stop k is over before minute t
                left -= waits[k];
                k++;
            }
            answers.push_back(stations[k]);
        }
        return answers;
    }
};
