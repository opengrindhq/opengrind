#include <string>
using namespace std;

class Solution {
public:
    long long numberOfWays(string s) {
        long long zerosTotal = 0;
        for (char c : s) {
            if (c == '0') zerosTotal++;
        }
        long long onesTotal = (long long)s.size() - zerosTotal;
        long long zerosSeen = 0, onesSeen = 0, ways = 0;
        for (char c : s) {
            if (c == '1') {
                // A middle one needs a zero on each side.
                ways += zerosSeen * (zerosTotal - zerosSeen);
                onesSeen++;
            } else {
                // A middle zero needs a one on each side.
                ways += onesSeen * (onesTotal - onesSeen);
                zerosSeen++;
            }
        }
        return ways;
    }
};
