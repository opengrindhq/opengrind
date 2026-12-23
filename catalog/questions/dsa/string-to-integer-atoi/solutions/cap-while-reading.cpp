#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int myAtoi(string s) {
        size_t i = 0, n = s.size();
        while (i < n && s[i] == ' ') i++;
        long long sign = 1;
        if (i < n && (s[i] == '+' || s[i] == '-')) {
            if (s[i] == '-') sign = -1;
            i++;
        }
        const long long cap = 2147483648LL;
        long long value = 0;
        while (i < n && s[i] >= '0' && s[i] <= '9') {
            long long digit = s[i] - '0';
            long long grown = value * 10 + digit;
            // Past the cap the answer is settled, so the exact number no longer matters.
            value = min(grown, cap);
            i++;
        }
        long long answer = max(-cap, min(sign * value, cap - 1));
        return (int)answer;
    }
};
