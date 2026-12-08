#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reformatNumber(string number) {
        string digits;
        for (char ch : number) {
            if (ch >= '0' && ch <= '9') digits += ch;
        }
        vector<string> blocks;
        while (digits.size() > 4) {
            blocks.push_back(digits.substr(0, 3));
            digits = digits.substr(3);
        }
        if (digits.size() == 4) {
            // Two pairs, so no block is left with a single digit.
            blocks.push_back(digits.substr(0, 2));
            blocks.push_back(digits.substr(2));
        } else {
            blocks.push_back(digits);
        }
        string out;
        for (size_t i = 0; i < blocks.size(); i++) {
            if (i > 0) out += "-";
            out += blocks[i];
        }
        return out;
    }
};
