#include <string>
using namespace std;

class Solution {
public:
    string reverseSquareEvenDigits(int n) {
        string text = to_string(n);
        string flipped(text.rbegin(), text.rend());
        long long back = stoll(flipped);  // a number has no leading zeros, so they drop away here
        string square = to_string(back * back);
        string kept;
        for (char digit : square) {
            if (string("02468").find(digit) != string::npos) {
                if (!kept.empty()) kept += ' ';
                kept += digit;
            }
        }
        return kept;
    }
};
