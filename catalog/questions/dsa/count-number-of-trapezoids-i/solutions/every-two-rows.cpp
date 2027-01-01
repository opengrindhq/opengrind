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
        vector<int> ys;
        vector<long long> sides;  // sides[i] is how many sides row ys[i] gives
        for (auto& row : rows) {
            long long count = row.second;
            ys.push_back(row.first);
            sides.push_back(count * (count - 1) / 2);
        }
        long long total = 0;
        for (size_t i = 0; i + 1 < ys.size(); i++) {
            for (size_t j = i + 1; j < ys.size(); j++) {
                long long made = sides[i] % MOD * sides[j];
                total = (total + made) % MOD;
            }
        }
        return (int)total;
    }
};
