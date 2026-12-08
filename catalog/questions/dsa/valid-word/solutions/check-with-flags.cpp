#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool isValid(string word) {
        if (word.size() < 3) {
            return false;
        }
        bool hasVowel = false;
        bool hasConsonant = false;
        for (char c : word) {
            if (c >= '0' && c <= '9') {
                continue;
            }
            if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))) {
                return false;
            }
            char lower = tolower(c);
            if (lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u') {
                hasVowel = true;
            } else {
                hasConsonant = true;
            }
        }
        return hasVowel && hasConsonant;
    }
};
