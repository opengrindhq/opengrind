#include <string>
using namespace std;

class Solution {
public:
    long long reverseAndAdd(int n) {
        const long long limit = 4294967295LL;
        const int most = 1000;  // additions allowed
        long long cur = n;
        int step = 0;  // additions made so far
        while (true) {
            string s = to_string(cur);
            string back(s.rbegin(), s.rend());
            if (s == back) return cur;
            if (step == most) return -1;
            long long reverse = stoll(back);  // leading zeros disappear here
            cur += reverse;
            step++;
            if (cur > limit) return -1;
        }
    }
};
