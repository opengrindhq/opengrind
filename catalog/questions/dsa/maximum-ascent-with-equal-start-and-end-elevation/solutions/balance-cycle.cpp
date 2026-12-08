#include <numeric>
using namespace std;

class Solution {
public:
    int maxAscent(int days, int up, int down) {
        int g = gcd(up, down);
        long long blockDays = (up + down) / g;
        long long blockGain = (long long)up * down / g;
        return (int)((days / blockDays) * blockGain);
    }
};
