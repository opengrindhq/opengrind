#include <string>
using namespace std;

class Solution {
public:
    bool validPalindrome(string s) {
        if (s == string(s.rbegin(), s.rend())) {
            return true;
        }
        for (int i = 0; i < (int)s.size(); i++) {
            string rest = s.substr(0, i) + s.substr(i + 1);
            string backwards(rest.rbegin(), rest.rend());
            if (rest == backwards) {
                return true;
            }
        }
        return false;
    }
};
