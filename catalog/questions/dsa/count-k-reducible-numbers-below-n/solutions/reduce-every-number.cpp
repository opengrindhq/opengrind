#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    static long long countOnes(long long x) {
        long long ones = 0;
        for (; x > 0; x >>= 1) ones += x & 1;
        return ones;
    }

public:
    int countKReducibleNumbers(string s, int k) {
        const long long MOD = 1000000007LL;
        // A longer s doesn't fit in a long long. The walk below could never reach the cap anyway.
        const long long CAP = 1LL << 61;
        long long n = 0;
        for (char ch : s) n = min(CAP, n * 2 + (ch - '0'));
        long long count = 0;
        for (long long number = 1; number < n; number++) {
            vector<long long> path = {number};  // the number, then what each step turns it into
            while (path.back() > 1) path.push_back(countOnes(path.back()));
            int steps = (int)path.size() - 1;
            if (steps <= k) count++;
        }
        return (int)(count % MOD);
    }
};
