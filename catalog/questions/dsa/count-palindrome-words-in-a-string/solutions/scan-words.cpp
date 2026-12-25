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
            int end = i - 1;
            int left = start, right = end;
            bool isPal = true;
            while (left < right) {
                int first = tolower((unsigned char)s[left]);
                int last = tolower((unsigned char)s[right]);
                if (first != last) {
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
