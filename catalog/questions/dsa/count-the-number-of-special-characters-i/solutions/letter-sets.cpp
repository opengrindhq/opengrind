#include <string>
using namespace std;

class Solution {
public:
    int numberOfSpecialChars(string word) {
        bool lowers[26] = {}, uppers[26] = {};
        for (char c : word) {
            if (c >= 'a' && c <= 'z') {
                lowers[c - 'a'] = true;
            } else {
                uppers[c - 'A'] = true;
            }
        }
        int count = 0;
        for (int i = 0; i < 26; i++) {
            if (lowers[i] && uppers[i]) count++;
        }
        return count;
    }
};
