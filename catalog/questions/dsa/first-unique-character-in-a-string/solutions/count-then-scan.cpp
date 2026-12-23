#include <string>
using namespace std;

class Solution {
public:
    int firstUniqChar(string s) {
        int counts[26] = {0};  // one slot for each letter, a to z
        for (char letter : s) {
            int slot = letter - 'a';
            counts[slot]++;
        }
        for (int i = 0; i < (int)s.size(); i++) {
            int slot = s[i] - 'a';
            if (counts[slot] == 1) {
                return i;  // the first position whose letter is there once
            }
        }
        return -1;
    }
};
