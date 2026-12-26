#include <string>
using namespace std;

class Solution {
public:
    string removeConsecutiveDuplicates(string s) {
        for (size_t i = 1; i < s.size(); i++) {
            if (s[i] == s[i - 1]) {
                // Search the shorter string again until no repeat is left.
                return removeConsecutiveDuplicates(s.substr(0, i) + s.substr(i + 1));
            }
        }
        return s;
    }
};
