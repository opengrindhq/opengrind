#include <string>
using namespace std;

class Solution {
public:
    string removeConsecutiveDuplicates(string s) {
        string kept;
        walk(s, 0, kept);
        return kept;
    }

    void walk(const string& s, size_t i, string& kept) {
        if (i == s.size()) return;
        // A letter equal to the one right before it in the original string is a repeat, so it is skipped.
        if (i == 0 || s[i] != s[i - 1]) kept += s[i];
        walk(s, i + 1, kept);
    }
};
