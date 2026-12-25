#include <string>
using namespace std;

class Solution {
    static bool isPalindrome(const string& s) {
        return s == string(s.rbegin(), s.rend());
    }

public:
    string nearestPalindromic(string n) {
        long long x = stoll(n);
        long long d = 1;
        while (true) {
            long long below = x - d;
            long long above = x + d;
            string low = to_string(below);
            string high = to_string(above);
            // The smaller number first, so a tie goes to it.
            if (below >= 0 && isPalindrome(low)) return low;
            if (isPalindrome(high)) return high;
            d++;
        }
    }
};
