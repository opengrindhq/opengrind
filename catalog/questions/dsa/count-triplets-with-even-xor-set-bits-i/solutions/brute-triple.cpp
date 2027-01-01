#include <vector>
using namespace std;

class Solution {
public:
    long long countEvenXorTriplets(vector<int>& a, vector<int>& b, vector<int>& c) {
        long long total = 0;
        for (int x : a)
            for (int y : b)
                for (int z : c) {
                    int xorValue = x ^ y ^ z;
                    int ones = __builtin_popcount(xorValue);
                    if (ones % 2 == 0) total++;
                }
        return total;
    }
};
