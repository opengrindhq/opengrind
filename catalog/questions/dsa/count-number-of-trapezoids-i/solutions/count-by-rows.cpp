#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countTrapezoids(vector<vector<int>>& points) {
        const long long MOD = 1000000007LL;
        unordered_map<int, long long> rows;  // y-coordinate -> how many points share it
        for (auto& p : points) {
            rows[p[1]]++;
        }
        long long total = 0;
        long long seen = 0;  // sides on the rows already passed
        for (auto& row : rows) {
            long long count = row.second;
            long long sides = count * (count - 1) / 2;
            long long made = sides % MOD * seen;
            total = (total + made) % MOD;
            seen += sides;
        }
        return (int)total;
    }
};
