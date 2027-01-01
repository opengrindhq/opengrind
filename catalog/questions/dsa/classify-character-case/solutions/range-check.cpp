#include <string>
using namespace std;

class Solution {
    bool isBetween(char ch, char first, char last) {
        bool inside = ch >= first && ch <= last;  // both ends belong to the run
        return inside;
    }

public:
    int classifyCharacterCase(char ch) {
        bool isUpper = isBetween(ch, 'A', 'Z');
        bool isLower = isBetween(ch, 'a', 'z');
        if (isUpper) return 1;
        if (isLower) return 0;
        return -1;
    }
};
