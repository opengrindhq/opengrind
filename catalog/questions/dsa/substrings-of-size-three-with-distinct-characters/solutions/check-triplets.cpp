#include <string>

using namespace std;

class Solution {
public:
    int countGoodSubstrings(string s) {
        if (s.length() < 3) {
            return 0;
        }
        int count = 0;
        for (size_t i = 0; i + 2 < s.length(); ++i) {
            if (s[i] != s[i + 1] && s[i] != s[i + 2] && s[i + 1] != s[i + 2]) {
                ++count;
            }
        }
        return count;
    }
};
