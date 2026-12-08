#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string makeSmallestPalindrome(string s) {
        int i = 0, j = (int)s.size() - 1;
        while (i < j) {
            char smaller = min(s[i], s[j]);
            s[i] = smaller;
            s[j] = smaller;
            i++;
            j--;
        }
        return s;
    }
};
