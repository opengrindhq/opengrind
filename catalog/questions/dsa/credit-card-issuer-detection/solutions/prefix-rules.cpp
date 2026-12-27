#include <string>
using namespace std;

class Solution {
    int firstDigits(const string& digits, int count) {
        return stoi(digits.substr(0, count));
    }

public:
    string findIssuer(string digits) {
        int n = digits.size();
        int one = firstDigits(digits, 1);
        if (one == 4) return "Lynx";
        if (n >= 2) {
            int two = firstDigits(digits, 2);
            if (two == 34 || two == 37) return "Orca";
            if (two >= 51 && two <= 55) return "Heron";
        }
        if (n >= 3) {
            int three = firstDigits(digits, 3);
            if (three >= 300 && three <= 305) return "Quill";
        }
        if (n >= 4) {
            int four = firstDigits(digits, 4);
            if (four >= 6000 && four <= 6099) return "Fenwick";
        }
        return "Unknown";
    }
};
