#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    int countKeyChanges(string s) {
        int changes = 0;
        for (size_t i = 1; i < s.size(); i++) {
            char before = tolower(s[i - 1]);
            char key = tolower(s[i]);
            if (key != before) changes++;
        }
        return changes;
    }
};
