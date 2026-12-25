#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool detectCapitalUse(string word) {
        int capitals = 0;
        for (char letter : word) {
            if (isupper(static_cast<unsigned char>(letter))) capitals++;
        }
        if (capitals == 0 || capitals == (int)word.size()) return true;
        return capitals == 1 && isupper(static_cast<unsigned char>(word[0]));
    }
};
