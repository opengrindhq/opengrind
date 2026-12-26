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
            char first = s[i];
            char second = s[i + 1];
            char third = s[i + 2];
            if (first != second && first != third && second != third) {
                ++count;
            }
        }
        return count;
    }
};
