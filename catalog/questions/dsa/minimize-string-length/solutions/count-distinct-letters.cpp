#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int minimizedStringLength(string s) {
        unordered_set<char> seen;
        for (char letter : s) {
            // Each letter can be cut to one copy, and that last copy can never be deleted.
            // A set keeps one of each, so adding a repeat changes nothing.
            seen.insert(letter);
        }
        return (int)seen.size();
    }
};
