#include <cctype>
#include <cstdlib>
#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string reformat(string s) {
        string letters, digits;
        for (char c : s) {
            if (isdigit(static_cast<unsigned char>(c))) {
                digits += c;
            } else {
                letters += c;
            }
        }
        if (abs((int)letters.size() - (int)digits.size()) > 1) {
            return "";
        }
        if (letters.size() < digits.size()) {
            swap(letters, digits);
        }
        string out;
        for (size_t i = 0; i < letters.size(); i++) {
            out += letters[i];
            if (i < digits.size()) {
                out += digits[i];
            }
        }
        return out;
    }
};
