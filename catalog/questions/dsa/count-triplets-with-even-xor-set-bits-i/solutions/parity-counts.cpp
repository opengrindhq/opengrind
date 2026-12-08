#include <vector>
using namespace std;

class Solution {
public:
    long long countEvenXorTriplets(vector<int>& a, vector<int>& b, vector<int>& c) {
        auto parityCounts = [](const vector<int>& values) {
            vector<long long> counts(2, 0);
            for (int v : values) counts[__builtin_popcount(v) % 2]++;
            return counts;
        };
        vector<long long> pa = parityCounts(a), pb = parityCounts(b), pc = parityCounts(c);
        long long total = 0;
        for (int x = 0; x < 2; x++)
            for (int y = 0; y < 2; y++)
                for (int z = 0; z < 2; z++)
                    if ((x + y + z) % 2 == 0) total += pa[x] * pb[y] * pc[z];
        return total;
    }
};
