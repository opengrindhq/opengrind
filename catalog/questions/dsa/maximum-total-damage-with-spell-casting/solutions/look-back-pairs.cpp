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
        vector<long long> best(d, 0);  // best[i]: best total using only the damages up to values[i]
        for (int i = 0; i < d; i++) {
            int v = values[i];
            int limit = v - 3;  // an earlier damage up to here fits with v
            long long earlier = 0;
            for (int j = 0; j < i; j++) {
                if (values[j] <= limit) earlier = max(earlier, best[j]);
            }
            long long group = groupTotal[v];
            long long cast = earlier + group;
            long long skip = i > 0 ? best[i - 1] : 0;
            best[i] = max(skip, cast);
        }
        return best[d - 1];
    }
};
