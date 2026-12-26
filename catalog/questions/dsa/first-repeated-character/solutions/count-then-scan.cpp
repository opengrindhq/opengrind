#include <string>
using namespace std;

class Solution {
public:
    char firstRepeated(string& s) {
        int counts[26] = {0};
        for (char ch : s) {
            counts[ch - 'a']++;
        }
        for (char ch : s) {
            if (counts[ch - 'a'] >= 2) {
                return ch;
            }
        }
        return '%';
    }
};
