#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool isIsogram(string text) {
        bool seen[26] = {false};
        for (char c : text) {
            if (!isalpha((unsigned char)c)) continue;
            int k = tolower((unsigned char)c) - 'a';
            if (seen[k]) return false;
            seen[k] = true;
        }
        return true;
    }
};
