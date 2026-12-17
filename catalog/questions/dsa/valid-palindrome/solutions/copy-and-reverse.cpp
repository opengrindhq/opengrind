#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool isPalindrome(string s) {
        string cleaned;
        for (unsigned char ch : s) {
            if (isalnum(ch)) {
                cleaned.push_back((char)tolower(ch));
            }
        }
        string backwards(cleaned.rbegin(), cleaned.rend());
        return cleaned == backwards;
    }
};
