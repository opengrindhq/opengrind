#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int uniqueMorseRepresentations(vector<string>& words) {
        const vector<string> morse = {".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---",
                                      "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-",
                                      "..-", "...-", ".--", "-..-", "-.--", "--.."};
        unordered_set<string> seen;
        for (const string& word : words) {
            string code;
            for (char ch : word) {
                const string& piece = morse[ch - 'a'];
                code += piece;
            }
            seen.insert(code);
        }
        return (int)seen.size();
    }
};
