#include <string>
using namespace std;

class Solution {
public:
    long long reverseAndAdd(int n) {
        const long long limit = 4294967295LL;
        long long cur = n;
        for (int step = 0; ; step++) {
            string s = to_string(cur);
            string r(s.rbegin(), s.rend());
            if (s == r) return cur;
            if (step == 1000) return -1;
            cur += stoll(r);
            if (cur > limit) return -1;
        }
    }
};
