#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string alternatingCase(string s) {
        int count = 0;
        for (char& c : s) {
            if (isalpha((unsigned char)c)) {
                c = (char)(count % 2 == 0 ? tolower((unsigned char)c) : toupper((unsigned char)c));
                count++;
            }
        }
        return s;
    }
};
