#include <string>
using namespace std;

class Solution {
public:
    int minSteps(string s, string t) {
        int need[26] = {0};  // one count for each letter, a to z
        for (char letter : s) {
            int slot = letter - 'a';
            need[slot]++;  // s needs one more of this letter
        }
        for (char letter : t) {
            int slot = letter - 'a';
            need[slot]--;  // t brings one of this letter
        }
        int steps = 0;
        for (int count : need) {
            if (count > 0) steps += count;  // t is short of this many
        }
        return steps;
    }
};
