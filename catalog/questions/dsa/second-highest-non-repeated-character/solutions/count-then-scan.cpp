#include <string>
using namespace std;

class Solution {
public:
    string secondHighestNonRepeated(string s) {
        int counts[26] = {0};
        for (char ch : s) {
            counts[ch - 'a']++;
        }
        int found = 0;
        for (int i = 25; i >= 0; i--) {
            if (counts[i] == 1) {
                found++;
                if (found == 2) {
                    return string(1, (char)('a' + i));
                }
            }
        }
        return "";
    }
};
