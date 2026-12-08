#include <string>
using namespace std;

class Solution {
public:
    string decodeSequence(string s) {
        string kind = s.substr(0, 3) == "000" ? "DNA" : "RNA";
        string table = " ACGTU";
        string decoded;
        for (size_t i = 3; i < s.size(); i += 3)
            decoded += table[stoi(s.substr(i, 3), nullptr, 2)];
        return kind + ": " + decoded;
    }
};
