#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxTaxiEarnings(int n, vector<vector<int>>& rides) {
        // byEnd[p] holds (pickup point, profit) for every ride that gets off at point p.
        vector<vector<pair<int, long long>>> byEnd(n + 1);
        for (auto& ride : rides) {
            byEnd[ride[1]].push_back({ride[0], ride[1] - ride[0] + ride[2]});
        }
        vector<long long> best(n + 1, 0);  // best[p]: the most money by point p; best[0] is a spare 0
        for (int point = 1; point <= n; point++) {
            long long kept = best[point - 1];  // nobody gets off here
            best[point] = kept;
            for (auto& [start, profit] : byEnd[point]) {
                long long total = best[start] + profit;  // this ride is the last one
                best[point] = max(best[point], total);
            }
        }
        return best[n];
    }
};
