#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int uniqueMorseRepresentations(vector<string>& words) {
        const vector<string> morse = {".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---",
                                      "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-",
                                      "..-", "...-", ".--", "-..-", "-.--", "--.."};
        vector<string> codes;
        for (const string& word : words) {
            string code;
            for (char ch : word) {
                const string& piece = morse[ch - 'a'];
                code += piece;
            }
            size_t at = 0;
            while (at < codes.size() && codes[at] != code) {
                at++;
            }
            if (at == codes.size()) {
                codes.push_back(code);
            }
        }
        return (int)codes.size();
    }
};
