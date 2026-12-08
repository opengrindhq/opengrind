#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string encodeKeypad(string s) {
        vector<string> groups = {"abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};
        int digitOf[26], pressOf[26];
        for (int g = 0; g < 8; g++) {
            for (int p = 0; p < (int)groups[g].size(); p++) {
                digitOf[groups[g][p] - 'a'] = g + 2;
                pressOf[groups[g][p] - 'a'] = p + 1;
            }
        }
        string out;
        int previous = -1;
        for (char ch : s) {
            if (ch == ' ') continue;
            int c = ch - 'a';
            if (digitOf[c] == previous) out += '#';
            out.append((size_t)pressOf[c], (char)('0' + digitOf[c]));
            previous = digitOf[c];
        }
        return out;
    }
};
