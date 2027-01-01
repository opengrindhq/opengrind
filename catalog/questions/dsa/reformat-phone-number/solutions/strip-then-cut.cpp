#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reformatNumber(string number) {
        vector<string> blocks;
        string digits;
        for (char ch : number) {
            if (ch >= '0' && ch <= '9') digits += ch;
        }
        while (digits.size() > 4) {
            string block = digits.substr(0, 3);
            blocks.push_back(block);
            digits = digits.substr(3);  // everything after the block is copied into a new string
        }
        if (digits.size() == 4) {
            // Two pairs, so no block is left with a single digit.
            blocks.push_back(digits.substr(0, 2));
            blocks.push_back(digits.substr(2));
        } else {
            blocks.push_back(digits);
        }
        string answer;
        for (size_t i = 0; i < blocks.size(); i++) {
            if (i > 0) answer += "-";
            answer += blocks[i];
        }
        return answer;
    }
};
