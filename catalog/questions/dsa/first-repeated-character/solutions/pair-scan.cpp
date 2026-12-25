#include <string>
using namespace std;

class Solution {
public:
    char firstRepeated(string& s) {
        for (int i = 0; i < (int)s.size(); i++) {
            string rest = s.substr(i + 1);
            if (rest.find(s[i]) != string::npos) {
                return s[i];
            }
        }
        return '%';
    }
};
