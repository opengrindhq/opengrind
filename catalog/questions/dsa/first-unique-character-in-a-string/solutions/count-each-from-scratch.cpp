#include <string>
using namespace std;

class Solution {
public:
    int firstUniqChar(string s) {
        for (int i = 0; i < (int)s.size(); i++) {
            char letter = s[i];
            int count = 0;
            for (char other : s) {  // reads the whole string
                if (other == letter) count++;
            }
            if (count == 1) return i;
        }
        return -1;
    }
};
