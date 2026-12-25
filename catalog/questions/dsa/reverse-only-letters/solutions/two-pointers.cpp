#include <string>
#include <cctype>
using namespace std;

class Solution {
public:
    string reverseOnlyLetters(string s) {
        string chars = s;
        int left = 0, right = (int)chars.size() - 1;
        while (left < right) {
            char first = chars[left], last = chars[right];
            if (!isalpha((unsigned char)first)) {
                left++;
            } else if (!isalpha((unsigned char)last)) {
                right--;
            } else {
                chars[left] = last;
                chars[right] = first;
                left++;
                right--;
            }
        }
        return chars;
    }
};
