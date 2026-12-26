#include <string>
using namespace std;

class Solution {
public:
    string makeFancyString(string s) {
        while (true) {
            bool deleted = false;
            for (size_t i = 0; i + 2 < s.size(); i++) {
                if (s[i] == s[i + 1] && s[i + 1] == s[i + 2]) {
                    s = s.substr(0, i) + s.substr(i + 1);
                    deleted = true;
                    break;
                }
            }
            if (!deleted) {
                return s;
            }
        }
    }
};
