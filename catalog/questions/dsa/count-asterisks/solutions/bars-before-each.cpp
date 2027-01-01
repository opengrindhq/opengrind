#include <string>
using namespace std;

class Solution {
public:
    int countAsterisks(string s) {
        int count = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            char ch = s[i];
            if (ch == '*') {
                int bars = 0;
                for (int j = 0; j < i; j++) {
                    if (s[j] == '|') {
                        bars++;
                    }
                }
                // An even number of bars means every pair that opened has closed.
                if (bars % 2 == 0) {
                    count++;
                }
            }
        }
        return count;
    }
};
