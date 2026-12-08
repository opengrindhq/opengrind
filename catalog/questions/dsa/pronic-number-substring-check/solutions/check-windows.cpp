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
                value = value * 10 + (s[end] - '0');
                if (value == 0) continue;
                long long m = 4 * value + 1;
                long long root = llround(sqrt((double)m));
                if (root * root == m) return true;
            }
        }
        return false;
    }
};
