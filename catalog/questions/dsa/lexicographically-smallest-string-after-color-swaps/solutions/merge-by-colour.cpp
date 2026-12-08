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
        while (i < black.size() && j < white.size()) {
            if (black[i] < white[j]) out += black[i++];
            else out += white[j++];
        }
        out += black.substr(i);
        out += white.substr(j);
        return out;
    }
};
