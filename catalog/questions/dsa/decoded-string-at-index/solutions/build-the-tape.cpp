#include <string>
using namespace std;

class Solution {
public:
    string decodeAtIndex(string s, int k) {
        string tape;
        for (char ch : s) {
            if (ch >= '2' && ch <= '9') {
                string copy = tape;
                for (int times = 1; times < ch - '0'; times++) {
                    tape += copy;
                }
            } else {
                tape += ch;
            }
        }
        return string(1, tape[k - 1]);
    }
};
