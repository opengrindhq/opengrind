#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSpecialChars(string word) {
        vector<int> lastLower(26, -1), firstUpper(26, -1);
        for (int i = 0; i < (int)word.size(); i++) {
            char ch = word[i];
            if (ch >= 'a' && ch <= 'z') {
                lastLower[ch - 'a'] = i;
            } else if (firstUpper[ch - 'A'] == -1) {
                firstUpper[ch - 'A'] = i;
            }
        }
        int count = 0;
        for (int c = 0; c < 26; c++) {
            if (lastLower[c] != -1 && firstUpper[c] != -1 && lastLower[c] < firstUpper[c]) count++;
        }
        return count;
    }
};
