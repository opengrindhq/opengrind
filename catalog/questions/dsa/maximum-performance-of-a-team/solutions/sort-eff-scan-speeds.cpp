#include <algorithm>
#include <functional>
#include <vector>

using namespace std;

class Solution {
public:
    int maxPerformance(int n, vector<int>& speed, vector<int>& efficiency, int k) {
        vector<pair<int, int>> workers(n);
        for (int i = 0; i < n; ++i) {
            workers[i] = {efficiency[i], speed[i]};
        }
        sort(workers.rbegin(), workers.rend());

        long long best = 0;
        vector<int> seen_speeds;

        for (auto& w : workers) {
            int eff = w.first;
            int spd = w.second;

            seen_speeds.push_back(spd);
            // Sort every speed seen so far again, only to find the k largest.
            vector<int> ranked = seen_speeds;
            sort(ranked.begin(), ranked.end(), greater<int>());
            long long speed_sum = 0;
            for (int j = 0; j < k && j < (int)ranked.size(); ++j) {
                speed_sum += ranked[j];
            }
            long long performance = speed_sum * eff;
            best = max(best, performance);
        }

        return best % 1000000007;
    }
};
