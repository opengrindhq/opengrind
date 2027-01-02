#include <string>
using namespace std;

class Solution {
public:
    string decodeSequence(string s) {
        string head = s.substr(0, 3);
        string kind = head == "000" ? "DNA" : "RNA";
        string table = " ACGTU";
        string decoded;
        for (size_t i = 3; i < s.size(); i += 3) {
            size_t end = i + 3;
            string block = s.substr(i, end - i);
            int number = stoi(block, nullptr, 2);
            char letter = table[number];
            decoded += letter;
        }
        return kind + ": " + decoded;
    }
};
