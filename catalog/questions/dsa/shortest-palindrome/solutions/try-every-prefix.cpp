#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string shortestPalindrome(string s) {
        int n = s.size();
        for (int k = n; k >= 0; k--) {
            int lo = 0, hi = k - 1;
            while (lo < hi && s[lo] == s[hi]) {
                lo++;
                hi--;
            }
            if (lo >= hi) {
                string tail = s.substr(k);
                reverse(tail.begin(), tail.end());
                return tail + s;
            }
        }
        return s;
    }
};
