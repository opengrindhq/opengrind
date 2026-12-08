#include <string>
using namespace std;

class Solution {
public:
    string longestPalindrome(string s) {
        int n = s.size(), bestStart = 0, bestLength = 1;
        for (int center = 0; center < n; center++) {
            for (int parity = 0; parity < 2; parity++) {
                int left = center, right = center + parity;
                while (left >= 0 && right < n && s[left] == s[right]) {
                    left--;
                    right++;
                }
                int length = right - left - 1;
                if (length > bestLength) {
                    bestStart = left + 1;
                    bestLength = length;
                }
            }
        }
        return s.substr(bestStart, bestLength);
    }
};
