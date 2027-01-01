#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string keypadSequence(string sentence) {
        vector<string> keys = {"abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};
        unordered_map<char, string> table;
        for (int k = 0; k < (int)keys.size(); k++) {
            char digit = (char)('2' + k);
            for (int place = 0; place < (int)keys[k].size(); place++) {
                char letter = keys[k][place];
                int presses = place + 1;
                table[letter] = string(presses, digit);
            }
        }
        string out;
        for (char ch : sentence) {
            const string& typed = table[ch];
            out += typed;
        }
        return out;
    }
};
