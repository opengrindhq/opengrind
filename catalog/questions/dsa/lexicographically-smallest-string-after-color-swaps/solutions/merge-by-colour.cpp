#include <string>
using namespace std;

class Solution {
public:
    string smallestAfterColorSwaps(string s, string colors) {
        string black, white;
        for (char c : s) {
            if (colors[c - 'a'] == 'B') black += c;
            else white += c;
        }
        string out;
        size_t i = 0, j = 0;
        while (i < black.size() || j < white.size()) {
            char letter;
            if (j == white.size() || (i < black.size() && black[i] < white[j])) {
                letter = black[i];
                i++;
            } else {
                letter = white[j];
                j++;
            }
            out += letter;
        }
        return out;
    }
};
