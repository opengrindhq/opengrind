#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTotalDamage(vector<int>& power) {
        map<long long, long long> weight;
        for (int p : power) weight[p] += p;
        vector<long long> values;
        vector<long long> totals;
        for (auto it = weight.begin(); it != weight.end(); ++it) {
            values.push_back(it->first);
            totals.push_back(it->second);
        }
        int d = values.size();
        // best[i]: best total using only the first i distinct damages.
        vector<long long> best(d + 1, 0);
        for (int idx = 0; idx < d; idx++) {
            // Only damages at most values[idx] - 3 can be cast together with values[idx].
            int j = upper_bound(values.begin(), values.begin() + idx, values[idx] - 3) - values.begin();
            best[idx + 1] = max(best[idx], best[j] + totals[idx]);
        }
        return best[d];
    }
};
