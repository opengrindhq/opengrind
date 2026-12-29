#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool strongPasswordCheckerIi(string password) {
        if (password.size() < 8) {
            return false;
        }
        const string special = "!@#$%^&*()-+";
        bool hasLower = false, hasUpper = false, hasDigit = false, hasSpecial = false;
        for (size_t i = 0; i < password.size(); i++) {
            char c = password[i];
            if (i > 0 && c == password[i - 1]) {
                return false;
            }
            if (islower(c)) {
                hasLower = true;
            } else if (isupper(c)) {
                hasUpper = true;
            } else if (isdigit(c)) {
                hasDigit = true;
            } else if (special.find(c) != string::npos) {
                hasSpecial = true;
            }
        }
        return hasLower && hasUpper && hasDigit && hasSpecial;
    }
};
