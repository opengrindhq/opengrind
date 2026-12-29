#include <algorithm>
#include <cmath>
#include <string>
using namespace std;

class Solution {
public:
    bool hasPronicSubstring(string s) {
        int n = s.size();
        for (int start = 0; start < n; start++) {
            long long value = 0;
            for (int end = start; end < min(n, start + 9); end++) {
                int digit = s[end] - '0';
                value = value * 10 + digit;
                if (value == 0) continue;
                long long m = 4 * value + 1;
                long long root = llround(sqrt((double)m));
                long long square = root * root;
                if (square == m) return true;  // a full square only when value is N * (N + 1)
            }
        }
        return false;
    }
};
