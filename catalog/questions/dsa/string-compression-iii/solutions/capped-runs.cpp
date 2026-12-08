#include <string>
using namespace std;

class Solution {
public:
    string compressedString(string word) {
        string out;
        size_t i = 0;
        while (i < word.size()) {
            char letter = word[i];
            int run = 0;
            // A chunk holds at most nine letters, so a longer stretch is split across chunks.
            while (i < word.size() && word[i] == letter && run < 9) {
                i++;
                run++;
            }
            out += to_string(run);
            out += letter;
        }
        return out;
    }
};
