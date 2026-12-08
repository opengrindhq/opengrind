#include <string>
using namespace std;

class Solution {
public:
    int percentageLetter(string s, char letter) {
        int matches = 0;
        for (char c : s) {
            if (c == letter) matches++;
        }
        return matches * 100 / (int)s.size();
    }
};
