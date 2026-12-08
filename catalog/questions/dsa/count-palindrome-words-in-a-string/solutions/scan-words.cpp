#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    int countPalindromeWords(string s) {
        int count = 0;
        int i = 0, n = (int)s.size();
        while (i < n) {
            if (isspace((unsigned char)s[i])) {
                i++;
                continue;
            }
            int start = i;
            while (i < n && !isspace((unsigned char)s[i])) {
                i++;
            }
            int left = start, right = i - 1;
            bool isPal = true;
            while (left < right) {
                if (tolower((unsigned char)s[left]) != tolower((unsigned char)s[right])) {
                    isPal = false;
                    break;
                }
                left++;
                right--;
            }
            if (isPal) count++;
        }
        return count;
    }
};
