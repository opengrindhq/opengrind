#include <string>
using namespace std;

class Solution {
public:
    char findTheDifference(string s, string t) {
        // A letter that appears in both strings cancels itself out under XOR, leaving only the extra letter.
        int acc = 0;
        for (char c : s) acc ^= c;
        for (char c : t) acc ^= c;
        return (char)acc;
    }
};
