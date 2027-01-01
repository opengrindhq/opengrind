#include <algorithm>
#include <array>
using namespace std;

class Solution {
public:
    int stringCount(int n) {
        const long long MOD = 1000000007LL;
        // now[e][seen]: strings with e copies of e (2 means two or more).
        // seen is 0 for no l and no t, 1 for l, 2 for t, 3 for both.
        array<array<long long, 4>, 3> now{};
        now[0][0] = 1;  // the empty string
        for (int letter = 1; letter <= n; letter++) {
            array<array<long long, 4>, 3> before = now;
            now = {};
            for (int e = 0; e < 3; e++) {
                for (int seen = 0; seen < 4; seen++) {
                    long long ways = before[e][seen];
                    now[e][seen] += 23 * ways;            // any letter but l, e and t
                    now[e][seen | 1] += ways;             // an l
                    now[e][seen | 2] += ways;             // a t
                    now[min(2, e + 1)][seen] += ways;     // an e
                }
            }
            for (auto& line : now) {
                for (long long& ways : line) ways %= MOD;
            }
        }
        return (int)now[2][3];
    }
};
