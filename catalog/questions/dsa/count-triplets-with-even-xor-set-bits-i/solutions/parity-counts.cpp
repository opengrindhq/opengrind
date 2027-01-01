#include <vector>
using namespace std;

class Solution {
public:
    long long countEvenXorTriplets(vector<int>& a, vector<int>& b, vector<int>& c) {
        vector<long long> pa = parityCounts(a);
        vector<long long> pb = parityCounts(b);
        vector<long long> pc = parityCounts(c);
        long long total = 0;
        for (int x = 0; x < 2; x++)
            for (int y = 0; y < 2; y++)
                for (int z = 0; z < 2; z++) {
                    int odds = x + y + z;
                    long long group = pa[x] * pb[y] * pc[z];
                    if (odds % 2 == 0) total += group;
                }
        return total;
    }

private:
    vector<long long> parityCounts(const vector<int>& values) {
        vector<long long> counts(2, 0);
        for (int v : values) {
            int ones = __builtin_popcount(v);
            counts[ones % 2]++;
        }
        return counts;
    }
};
