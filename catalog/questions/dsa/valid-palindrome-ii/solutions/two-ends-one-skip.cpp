#include <string>
using namespace std;

class Solution {
public:
    bool validPalindrome(string s) {
        int left = 0, right = (int)s.size() - 1;
        while (left < right) {
            char first = s[left], last = s[right];
            if (first != last) {
                // Only removing one of these two letters can help: drop the left one, or the right one.
                return readsSame(s, left + 1, right) || readsSame(s, left, right - 1);
            }
            left++;
            right--;
        }
        return true;
    }

private:
    bool readsSame(const string& s, int lo, int hi) {
        while (lo < hi) {
            char a = s[lo], b = s[hi];
            if (a != b) {
                return false;  // the one removal is already used
            }
            lo++;
            hi--;
        }
        return true;
    }
};
