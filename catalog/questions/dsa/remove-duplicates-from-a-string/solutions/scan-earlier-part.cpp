#include <string>
using namespace std;

class Solution {
public:
    string removeDuplicates(string s) {
        string out;
        for (int i = 0; i < (int)s.size(); i++) {
            char ch = s[i];
            int j = 0;
            while (j < i && s[j] != ch) {
                j++;
            }
            if (j == i) {
                out += ch;
            }
        }
        return out;
    }
};
