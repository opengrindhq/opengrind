#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string sortLetters(string s) {
        string chars = s;
        int n = chars.size();
        for (int i = 0; i < n; i++) {
            if (isLetter(chars[i])) {
                // Find the smallest letter from here on. Uppercase letters have smaller codes.
                int smallest = i;
                for (int j = i + 1; j < n; j++) {
                    if (isLetter(chars[j]) && chars[j] < chars[smallest]) smallest = j;
                }
                swap(chars[i], chars[smallest]);
            }
        }
        return chars;
    }

private:
    bool isLetter(char c) {
        return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    }
};
