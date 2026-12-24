#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int jobScheduling(vector<int>& startTime, vector<int>& endTime, vector<int>& profit) {
        int n = startTime.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return endTime[a] < endTime[b]; });

        vector<int> chain(n);  // chain[i]: most profit when job i is the last one taken
        for (int i = 0; i < n; i++) {
            int start = startTime[order[i]], gain = profit[order[i]];
            int before = 0;  // the best total among the jobs that end by this start
            for (int j = 0; j < i; j++) {
                if (endTime[order[j]] <= start) before = max(before, chain[j]);
            }
            chain[i] = before + gain;
        }
        return *max_element(chain.begin(), chain.end());
    }
};
