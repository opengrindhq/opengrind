#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string makeLargestSpecial(string s) {
        vector<string> pieces;
        int balance = 0;
        size_t start = 0;
        for (size_t i = 0; i < s.size(); i++) {
            balance += s[i] == '1' ? 1 : -1;
            if (balance == 0) {
                pieces.push_back("1" + makeLargestSpecial(s.substr(start + 1, i - start - 1)) + "0");
                start = i + 1;
            }
        }
        sort(pieces.rbegin(), pieces.rend());
        string result;
        for (const string& piece : pieces) {
            result += piece;
        }
        return result;
    }
};
