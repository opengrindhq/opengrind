#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    string sortLetters(string s) {
        string upper, lower;
        for (char c : s) {
            if (c >= 'A' && c <= 'Z') upper += c;
            else if (c >= 'a' && c <= 'z') lower += c;
        }
        sort(upper.begin(), upper.end());
        sort(lower.begin(), lower.end());
        string letters = upper + lower;

        string chars = s;
        size_t k = 0;  // the next letter to write
        for (size_t i = 0; i < chars.size(); i++) {
            if (isLetter(chars[i])) chars[i] = letters[k++];
        }
        return chars;
    }

private:
    bool isLetter(char c) {
        return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    }
};
