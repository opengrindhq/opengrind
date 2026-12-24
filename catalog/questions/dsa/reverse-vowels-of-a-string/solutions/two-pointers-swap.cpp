#include <string>
using namespace std;

class Solution {
public:
    string reverseVowels(string s) {
        int left = 0, right = (int)s.size() - 1;
        while (left < right) {
            while (left < right && !isVowel(s[left])) {
                left++;
            }
            while (left < right && !isVowel(s[right])) {
                right--;
            }
            if (left < right) {
                char first = s[left], last = s[right];
                s[left] = last;
                s[right] = first;
                left++;
                right--;
            }
        }
        return s;
    }

private:
    bool isVowel(char c) {
        return string("aeiouAEIOU").find(c) != string::npos;
    }
};
