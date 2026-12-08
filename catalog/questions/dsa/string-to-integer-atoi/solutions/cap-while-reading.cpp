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
        long long value = 0;
        while (i < n && s[i] >= '0' && s[i] <= '9') {
            // Capping at 2^31 keeps the value small and still gives the right clamp at the end.
            value = min(value * 10 + (s[i] - '0'), 2147483648LL);
            i++;
        }
        return (int)max(-2147483648LL, min(sign * value, 2147483647LL));
    }
};
