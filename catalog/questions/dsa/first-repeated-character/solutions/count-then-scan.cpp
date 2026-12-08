#include <string>
using namespace std;

class Solution {
public:
    char firstRepeated(string& s) {
        int counts[26] = {0};
        for (char c : s) {
            counts[c - 'a']++;
        }
        for (char c : s) {
            if (counts[c - 'a'] >= 2) {
                return c;
            }
        }
        return '%';
    }
};
