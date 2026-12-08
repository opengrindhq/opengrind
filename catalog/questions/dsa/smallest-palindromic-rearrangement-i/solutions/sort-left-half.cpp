#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string smallestPalindrome(string s) {
        int n = s.size();
        string left = s.substr(0, n / 2);
        sort(left.begin(), left.end());
        string mid = n % 2 ? string(1, s[n / 2]) : string();
        string right = left;
        reverse(right.begin(), right.end());
        return left + mid + right;
    }
};
