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
        for (char c : password) {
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
        if (!(hasLower && hasUpper && hasDigit && hasSpecial)) {
            return false;
        }
        for (size_t i = 1; i < password.size(); i++) {
            if (password[i] == password[i - 1]) {
                return false;
            }
        }
        return true;
    }
};
