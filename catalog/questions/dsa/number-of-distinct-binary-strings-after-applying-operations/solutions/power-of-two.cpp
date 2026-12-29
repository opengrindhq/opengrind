#include <string>
using namespace std;

class Solution {
public:
    int countReachable(string s, int k) {
        const long long MOD = 1000000007LL;
        long long windows = (long long)s.size() - k + 1;
        long long base = 2, result = 1, left = windows;
        while (left > 0) {
            if (left % 2 == 1) result = result * base % MOD;
            base = base * base % MOD;
            left /= 2;
        }
        return (int)result;
    }
};
