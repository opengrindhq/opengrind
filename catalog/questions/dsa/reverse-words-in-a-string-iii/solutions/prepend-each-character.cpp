#include <string>
using namespace std;

class Solution {
public:
    string reverseWords(string s) {
        string words;
        size_t start = 0;
        while (start < s.size()) {
            size_t space = s.find(' ', start);
            if (space == string::npos) space = s.size();
            string reversedWord;
            for (size_t i = start; i < space; i++) {
                reversedWord = s[i] + reversedWord;
            }
            if (!words.empty()) words += ' ';
            words += reversedWord;
            start = space + 1;
        }
        return words;
    }
};
