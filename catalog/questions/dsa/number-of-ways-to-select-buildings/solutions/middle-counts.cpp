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
        for (char ch : s) {
            long long before, after;
            if (ch == '1') {
                // A middle one needs a zero on each side.
                before = zerosSeen;
                after = zerosTotal - zerosSeen;
                onesSeen++;
            } else {
                // A middle zero needs a one on each side.
                before = onesSeen;
                after = onesTotal - onesSeen;
                zerosSeen++;
            }
            long long picks = before * after;
            ways += picks;
        }
        return ways;
    }
};
