#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxTaxiEarnings(int n, vector<vector<int>>& rides) {
        vector<vector<pair<int, long long>>> byEnd(n + 1);
        for (auto& ride : rides) {
            byEnd[ride[1]].push_back({ride[0], ride[1] - ride[0] + ride[2]});
        }
        vector<long long> best(n + 1, 0);
        for (int point = 1; point <= n; point++) {
            best[point] = best[point - 1];
            for (auto& item : byEnd[point]) {
                best[point] = max(best[point], best[item.first] + item.second);
            }
        }
        return best[n];
    }
};
