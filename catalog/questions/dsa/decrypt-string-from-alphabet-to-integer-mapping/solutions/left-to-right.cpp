#include <string>
using namespace std;

class Solution {
public:
    string freqAlphabets(string s) {
        string out;
        size_t i = 0;
        while (i < s.size()) {
            // The character two places ahead, or a space past the end of the string.
            char ahead = i + 2 < s.size() ? s[i + 2] : ' ';
            int used;
            if (ahead == '#') {
                int number = (s[i] - '0') * 10 + (s[i + 1] - '0');
                char letter = char('a' + number - 1);
                out += letter;
                used = 3;
            } else {
                int number = s[i] - '0';
                char letter = char('a' + number - 1);
                out += letter;
                used = 1;
            }
            i += used;
        }
        return out;
    }
};
