#include <string>
using namespace std;

class Solution {
public:
    int percentageLetter(string s, char letter) {
        int matches = 0;
        for (char ch : s) {
            if (ch == letter) matches++;
        }
        int scaled = matches * 100;
        int percentage = scaled / (int)s.size();
        return percentage;
    }
};
