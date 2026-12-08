#include <string>
#include <cctype>
#include <utility>
using namespace std;

class Solution {
public:
    string reverseOnlyLetters(string s) {
        int left = 0, right = (int)s.size() - 1;
        while (left < right) {
            if (!isalpha((unsigned char)s[left])) {
                left++;
            } else if (!isalpha((unsigned char)s[right])) {
                right--;
            } else {
                swap(s[left], s[right]);
                left++;
                right--;
            }
        }
        return s;
    }
};
