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
                size_t pos = keys[k].find(ch);
                if (pos != string::npos) {
                    out += string(pos + 1, (char)('2' + k));
                    break;
                }
            }
        }
        return out;
    }
};
