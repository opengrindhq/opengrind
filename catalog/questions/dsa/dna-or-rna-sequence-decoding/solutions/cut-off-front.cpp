#include <string>
using namespace std;

class Solution {
public:
    string decodeSequence(string s) {
        string head = s.substr(0, 3);
        string kind = head == "000" ? "DNA" : "RNA";
        string decoded;
        string rest = s.substr(3);
        while (rest != "") {
            string block = rest.substr(0, 3);
            if (block == "001") {
                decoded += 'A';
            } else if (block == "010") {
                decoded += 'C';
            } else if (block == "011") {
                decoded += 'G';
            } else if (block == "100") {
                decoded += 'T';
            } else {
                decoded += 'U';
            }
            rest = rest.substr(3);
        }
        return kind + ": " + decoded;
    }
};
