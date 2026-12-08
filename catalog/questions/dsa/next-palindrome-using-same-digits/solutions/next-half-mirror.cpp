#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    string nextPalindrome(string s) {
        int n = s.size();
        int m = n / 2;
        string left = s.substr(0, m);
        string mid = (n % 2) ? s.substr(m, 1) : string();
        int i = (int)left.size() - 2;
        while (i >= 0 && left[i] >= left[i + 1]) i--;
        if (i < 0) return "";
        int j = (int)left.size() - 1;
        while (left[j] <= left[i]) j--;
        swap(left[i], left[j]);
        reverse(left.begin() + i + 1, left.end());
        string right = left;
        reverse(right.begin(), right.end());
        return left + mid + right;
    }
};
