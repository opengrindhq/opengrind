#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    string nextPalindrome(string s) {
        int n = s.size();
        int m = n / 2;
        string middle = (n % 2) ? s.substr(m, 1) : string();
        string left = s.substr(0, m);
        int last = m - 1;
        int tail = last;
        int i = tail - 1;
        while (i >= 0 && left[i] >= left[tail]) {
            tail = i;
            i--;
        }
        if (i < 0) return "";
        int j = last;
        while (left[j] <= left[i]) j--;
        swap(left[i], left[j]);
        reverse(left.begin() + tail, left.end());
        string right = left;
        reverse(right.begin(), right.end());
        return left + middle + right;
    }
};
