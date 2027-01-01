#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool isIsogram(string text) {
        bool seen[26] = {false};
        for (char letter : text) {
            char low = (char)tolower((unsigned char)letter);
            if (low < 'a' || low > 'z') continue;
            if (seen[low - 'a']) return false;
            seen[low - 'a'] = true;
        }
        return true;
    }
};
