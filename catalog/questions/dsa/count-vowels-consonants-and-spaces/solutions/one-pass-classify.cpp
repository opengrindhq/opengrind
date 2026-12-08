#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countVowelsConsonantsSpaces(string s) {
        int vowels = 0, consonants = 0, spaces = 0;
        for (char ch : s) {
            if (ch == ' ') {
                spaces++;
            } else if (string("aeiou").find(tolower(ch)) != string::npos) {
                vowels++;
            } else {
                consonants++;
            }
        }
        return {vowels, consonants, spaces};
    }
};
