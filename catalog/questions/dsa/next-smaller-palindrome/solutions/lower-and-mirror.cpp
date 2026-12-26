#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string nextSmallerPalindrome(string s) {
        int n = s.size();
        string half = s.substr(0, (n + 1) / 2);
        int i = half.size() - 1;
        while (half[i] == '0') {
            half[i] = '9';
            i--;
        }
        half[i]--;
        if (half[0] == '0') {
            // A leading zero means no palindrome of this length is smaller.
            return n == 1 ? string("0") : string(n - 1, '9');
        }
        string tail = half.substr(0, n / 2);
        reverse(tail.begin(), tail.end());
        return half + tail;
    }
};
