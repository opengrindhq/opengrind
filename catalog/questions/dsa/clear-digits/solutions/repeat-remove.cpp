#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string clearDigits(string s) {
        string chars = s;
        while (true) {
            int d = 0;
            while (d < (int)chars.size() && !isdigit((unsigned char)chars[d])) {
                d++;
            }
            if (d == (int)chars.size()) {
                return chars;
            }
            int j = d - 1;
            while (j >= 0 && isdigit((unsigned char)chars[j])) {
                j--;
            }
            if (j >= 0) {
                chars.erase(j, 1);
                d--;
            }
            chars.erase(d, 1);
        }
    }
};
