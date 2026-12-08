#include <string>
using namespace std;

class Solution {
public:
    bool validPalindrome(string s) {
        int l = 0, r = (int)s.size() - 1;
        while (l < r && s[l] == s[r]) {
            l++;
            r--;
        }
        // One removal can only fix the first mismatch: drop the left letter or the right letter.
        return l >= r || readsSameBetween(s, l + 1, r) || readsSameBetween(s, l, r - 1);
    }

private:
    bool readsSameBetween(const string& s, int l, int r) {
        while (l < r) {
            if (s[l] != s[r]) {
                return false;
            }
            l++;
            r--;
        }
        return true;
    }
};
