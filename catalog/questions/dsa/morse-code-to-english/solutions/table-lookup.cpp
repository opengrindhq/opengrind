#include <map>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string morseToEnglish(string code) {
        string alphabet = "abcdefghijklmnopqrstuvwxyz0123456789";
        vector<string> codes = {".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..", "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----."};
        map<string, char> table;
        for (size_t i = 0; i < codes.size(); i++) table[codes[i]] = alphabet[i];
        istringstream groups(code);
        string group, out;
        while (groups >> group) out += table[group];
        return out;
    }
};
