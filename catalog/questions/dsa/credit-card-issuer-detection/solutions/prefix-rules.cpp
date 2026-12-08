#include <string>
using namespace std;

class Solution {
public:
    string findIssuer(string digits) {
        int n = digits.size();
        if (digits[0] == '4') return "Lynx";
        if (n >= 2) {
            int two = stoi(digits.substr(0, 2));
            if (two == 34 || two == 37) return "Orca";
            if (two >= 51 && two <= 55) return "Heron";
        }
        if (n >= 3) {
            int three = stoi(digits.substr(0, 3));
            if (three >= 300 && three <= 305) return "Quill";
        }
        if (n >= 4) {
            int four = stoi(digits.substr(0, 4));
            if (four >= 6000 && four <= 6099) return "Fenwick";
        }
        return "Unknown";
    }
};
