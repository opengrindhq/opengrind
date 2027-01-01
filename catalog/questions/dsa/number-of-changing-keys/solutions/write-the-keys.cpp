#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    int countKeyChanges(string s) {
        string keys;
        for (char letter : s) {
            keys.push_back(tolower(letter));  // x and X both become x, the key they share
        }
        int changes = 0;
        for (size_t i = 1; i < keys.size(); i++) {
            char before = keys[i - 1];
            char key = keys[i];
            if (key != before) changes++;
        }
        return changes;
    }
};
