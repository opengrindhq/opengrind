#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int countTrapezoids(vector<vector<int>>& points) {
        const long long MOD = 1000000007LL;
        map<int, long long> rows;
        for (auto& p : points) {
            rows[p[1]]++;
        }
        long long total = 0;
        long long seen = 0;
        for (auto& kv : rows) {
            long long c = kv.second;
            long long pairs = c * (c - 1) / 2;
            total = (total + pairs % MOD * seen) % MOD;
            seen += pairs;
        }
        return (int)total;
    }
};
