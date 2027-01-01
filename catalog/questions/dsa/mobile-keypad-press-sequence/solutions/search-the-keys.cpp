#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string keypadSequence(string sentence) {
        vector<string> keys = {"abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};
        string out;
        for (char ch : sentence) {
            for (int k = 0; k < (int)keys.size(); k++) {
                size_t place = keys[k].find(ch);
                if (place != string::npos) {
                    char digit = (char)('2' + k);
                    size_t presses = place + 1;
                    string typed(presses, digit);
                    out += typed;
                    break;
                }
            }
        }
        return out;
    }
};
