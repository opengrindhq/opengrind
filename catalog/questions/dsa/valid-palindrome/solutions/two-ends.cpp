#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool isPalindrome(string s) {
        int left = 0, right = (int)s.size() - 1;
        while (left < right) {
            int first = tolower((unsigned char)s[left]), last = tolower((unsigned char)s[right]);
            if (!isalnum(first)) {
                left++; // only this end moves: the other hasn't met its partner yet
            } else if (!isalnum(last)) {
                right--;
            } else if (first != last) {
                return false;
            } else {
                left++;
                right--;
            }
        }
        return true;
    }
};
