#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTotalDamage(vector<int>& power) {
        map<int, long long> groupTotal;
        for (int p : power) groupTotal[p] += p;
        vector<int> values;
        for (auto& entry : groupTotal) values.push_back(entry.first);
        int d = values.size();
        vector<long long> best(d + 1, 0);  // best[i]: best total using only the first i different damages
        for (int i = 1; i <= d; i++) {
            int v = values[i - 1];
            int limit = v - 3;  // an earlier damage up to here fits with v
            // How many earlier damages fit.
            int j = upper_bound(values.begin(), values.begin() + i - 1, limit) - values.begin();
            long long group = groupTotal[v];
            long long cast = best[j] + group;
            long long skip = best[i - 1];
            best[i] = max(skip, cast);
        }
        return best[d];
    }
};
